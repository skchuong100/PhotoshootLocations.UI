import { Hono } from 'hono'
import { Env } from './types'
import { pbkdf2Hash, randomId } from './crypto'
import { setCookie, clearCookie } from './cookies'

const app = new Hono<{ Bindings: Env }>()

const json = <T>(c: any, body: T, status = 200) => c.json(body, status)
const nowSec = () => Math.floor(Date.now() / 1000)

const ACCESS_NAME = 'psl_access'
const REFRESH_NAME = 'psl_refresh'

app.get('/health', c => c.text('OK'))

app.post('/auth/register', async c => {
    const { email, password } = await c.req.json().catch(() => ({}))
    if (!email || !password) return json(c, { error: 'email and password required' }, 400)

    const db = c.env.DB
    const salt = randomId('s')
    const hash = await pbkdf2Hash(password, salt, c.env.PEPPER)
    const id = randomId('u')
    const created = nowSec()

    try {
        await db.prepare(
            `INSERT INTO users (id, email, pwd_hash, pwd_salt, created_at)
       VALUES (?, ?, ?, ?, ?)`
        ).bind(id, email.toLowerCase(), hash, salt, created).run()
    } catch (e: any) {
        if (String(e.message).includes('UNIQUE')) return json(c, { error: 'email already registered' }, 409)
        throw e
    }
    return json(c, { ok: true })
})

app.post('/auth/login', async c => {
    const { email, password } = await c.req.json().catch(() => ({}))
    if (!email || !password) return json(c, { error: 'email and password required' }, 400)

    const row = await c.env.DB.prepare(
        `SELECT id, pwd_hash, pwd_salt FROM users WHERE email = ?`
    ).bind(email.toLowerCase()).first<{ id: string, pwd_hash: string, pwd_salt: string }>()

    if (!row) return json(c, { error: 'invalid credentials' }, 401)

    const calc = await pbkdf2Hash(password, row.pwd_salt, c.env.PEPPER)
    if (calc !== row.pwd_hash) return json(c, { error: 'invalid credentials' }, 401)

    const accessTtl = parseInt(c.env.ACCESS_TTL_SEC || '900', 10)
    const refreshTtl = parseInt(c.env.REFRESH_TTL_SEC || '1209600', 10)
    const access = randomId('atk')
    const refresh = randomId('rtk')
    const rExp = nowSec() + refreshTtl

    await c.env.DB.prepare(
        `INSERT INTO refresh_tokens (id, user_id, token, expires_at, created_at)
     VALUES (?, ?, ?, ?, ?)`
    ).bind(randomId('r'), row.id, refresh, rExp, nowSec()).run()

    const secure = c.req.url.startsWith('https:')
    c.header('Set-Cookie', setCookie(ACCESS_NAME, access, accessTtl, secure), { append: true })
    c.header('Set-Cookie', setCookie(REFRESH_NAME, refresh, refreshTtl, secure), { append: true })
    return json(c, { ok: true })
})

app.post('/auth/logout', async c => {
    const secure = c.req.url.startsWith('https:')
    const cookie = c.req.header('Cookie') || ''
    const cookies = Object.fromEntries(
        cookie.split(/;\s*/).map(kv => kv.split('=').map(decodeURIComponent)).filter(kv => kv[0])
    )
    const refresh = cookies[REFRESH_NAME]
    if (refresh) {
        await c.env.DB.prepare(`DELETE FROM refresh_tokens WHERE token = ?`).bind(refresh).run()
    }
    c.header('Set-Cookie', clearCookie(ACCESS_NAME, secure), { append: true })
    c.header('Set-Cookie', clearCookie(REFRESH_NAME, secure), { append: true })
    return json(c, { ok: true })
})

app.post('/auth/refresh', async c => {
    const cookie = c.req.header('Cookie') || ''
    const cookies = Object.fromEntries(
        cookie.split(/;\s*/).map(kv => kv.split('=').map(decodeURIComponent)).filter(kv => kv[0])
    )
    const refresh = cookies[REFRESH_NAME]
    if (!refresh) return json(c, { error: 'no refresh' }, 401)

    const row = await c.env.DB.prepare(
        `SELECT user_id, expires_at FROM refresh_tokens WHERE token = ?`
    ).bind(refresh).first<{ user_id: string, expires_at: number }>()
    if (!row || row.expires_at < nowSec()) return json(c, { error: 'invalid or expired refresh' }, 401)

    const accessTtl = parseInt(c.env.ACCESS_TTL_SEC || '900', 10)
    const secure = c.req.url.startsWith('https:')
    const access = randomId('atk')
    c.header('Set-Cookie', setCookie(ACCESS_NAME, access, accessTtl, secure), { append: true })
    return json(c, { ok: true })
})

app.get('/discover', async c => {
    const db = c.env.DB
    const { q = '', page = '1', pageSize = '20' } = c.req.query()
    const p = Math.max(parseInt(page, 10) || 1, 1)
    const sz = Math.min(Math.max(parseInt(pageSize, 10) || 20, 1), 50)
    const like = `%${q}%`
    const start = (p - 1) * sz

    const results = await db.prepare(
        `SELECT id, name, type, lat, lng, address_line1, city, region, country, provider, external_place_id, created_at
     FROM locations
     WHERE name LIKE ? OR city LIKE ?
     ORDER BY created_at DESC
     LIMIT ? OFFSET ?`
    ).bind(like, like, sz, start).all()

    const count = await db.prepare(
        `SELECT COUNT(*) as c FROM locations WHERE name LIKE ? OR city LIKE ?`
    ).bind(like, like).first<{ c: number }>()

    return c.json({
        results: (results.results || []).map((r: any) => ({
            id: r.id,
            name: r.name,
            type: r.type,
            lat: r.lat,
            lng: r.lng,
            addressLine1: r.address_line1,
            city: r.city,
            region: r.region,
            country: r.country,
            provider: r.provider,
            externalPlaceId: r.external_place_id,
            //convert epoch seconds to ISO string
            createdAt: new Date((r.created_at as number) * 1000).toISOString()
        })),
        total: count?.c ?? 0,
        page: p,
        pageSize: sz
    })

})

app.get('/locations/:id', async c => {
    const id = c.req.param('id')
    const r = await c.env.DB.prepare(
        `SELECT id, name, type, lat, lng, address_line1, city, region, country, provider, external_place_id, created_at
     FROM locations WHERE id = ?`
    ).bind(id).first()
    if (!r) return c.json({ error: 'not found' }, 404)
    return c.json({
        id: r.id, name: r.name, type: r.type, lat: r.lat, lng: r.lng,
        addressLine1: r.address_line1, city: r.city, region: r.region, country: r.country,
        provider: r.provider, externalPlaceId: r.external_place_id,
        // convert here too
        createdAt: new Date((r.created_at as number) * 1000).toISOString()
    })

})

app.get('/locations/:id/media', c =>
    c.json([{ url: 'https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?w=640&q=55&auto=format&fit=max', attribution: 'Unsplash – mock', timeHint: 'sunset' }])
)
app.get('/locations/:id/hours', c => c.json({ openNow: null, weeklyText: null }))

export default app
