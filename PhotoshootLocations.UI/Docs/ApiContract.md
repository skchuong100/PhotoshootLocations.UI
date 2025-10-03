# API Contract (v1)

## GET /discover
Query: q?, tags?, lat?, lng?, radiusM?, page?, pageSize?
Returns:
{
  "results": [LocationDto],
  "total": number,
  "page": number,
  "pageSize": number
}

## GET /locations/:id
Returns: LocationDto

## GET /locations/:id/media
Returns: MediaItem[]

## GET /locations/:id/hours
Returns: HoursDto

### Types
LocationDto {
  id: string; name: string; type?: string;
  lat: number; lng: number;
  addressLine1?: string; city?: string; region?: string; country?: string;
  provider?: string; externalPlaceId?: string; createdAt: string (ISO)
}
MediaItem { url: string; attribution?: string; timeHint?: "day"|"sunset"|"night" }
HoursDto { openNow?: boolean; weeklyText?: string[] }
