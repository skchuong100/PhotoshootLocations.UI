// TEMPORARY: PBKDF2 as a stand-in for Argon2id on Workers.
// We'll swap to Argon2id WASM later.
export async function pbkdf2Hash(password: string, salt: string, pepper: string): Promise<string> {
    const enc = new TextEncoder()
    const keyMaterial = await crypto.subtle.importKey(
        'raw',
        enc.encode(password + pepper),
        { name: 'PBKDF2' },
        false,
        ['deriveBits']
    )
    const bits = await crypto.subtle.deriveBits(
        {
            name: 'PBKDF2',
            salt: enc.encode(salt),
            iterations: 210000, // strong-ish for dev; tune later
            hash: 'SHA-256'
        },
        keyMaterial,
        256
    )
    // to hex
    const view = new Uint8Array(bits)
    return Array.from(view).map(b => b.toString(16).padStart(2, '0')).join('')
}

export function randomId(prefix = ''): string {
    const arr = new Uint8Array(16)
    crypto.getRandomValues(arr)
    const hex = Array.from(arr).map(b => b.toString(16).padStart(2, '0')).join('')
    return prefix ? `${prefix}_${hex}` : hex
}
