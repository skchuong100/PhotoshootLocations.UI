export function setCookie(
    name: string,
    value: string,
    ttlSec: number,
    secure: boolean
): string {
    const expires = new Date(Date.now() + ttlSec * 1000).toUTCString()
    const flags = [
        `Path=/`,
        `SameSite=Lax`,
        secure ? `Secure` : ``,
        `HttpOnly`
    ].filter(Boolean).join('; ')
    return `${name}=${value}; Expires=${expires}; ${flags}`
}

export function clearCookie(name: string, secure: boolean): string {
    const flags = [
        `Path=/`,
        `SameSite=Lax`,
        secure ? `Secure` : ``,
        `HttpOnly`
    ].filter(Boolean).join('; ')
    return `${name}=; Expires=Thu, 01 Jan 1970 00:00:00 GMT; ${flags}`
}
