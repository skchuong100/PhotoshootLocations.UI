export type Env = {
  DB: D1Database
  CACHE: KVNamespace
  PEPPER: string
  ACCESS_TTL_SEC: string
  REFRESH_TTL_SEC: string
}

export type LocationDto = {
  id: string
  name: string
  type?: string | null
  lat: number
  lng: number
  addressLine1?: string | null
  city?: string | null
  region?: string | null
  country?: string | null
  provider?: string | null
  externalPlaceId?: string | null
  createdAt: number
}
