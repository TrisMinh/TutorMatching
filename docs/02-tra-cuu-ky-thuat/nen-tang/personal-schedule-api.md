# Personal schedule contract

`GET /api/v1/schedule/me` requires a Student or Tutor bearer token with a GUID `sub`. It accepts no caller-selected user ID. Upstream `/courses/mine` and `/bookings` enforce ownership with the forwarded token.

Optional `fromUtc`/`toUtc`: supply both in UTC, positive interval at most 366 days, or omit both for full calendar navigation. Overlap is `start < to AND end > from`.

200 returns an array of calendar items: `id` (course ID or `booking:<GUID>`), `title`, `tutorId`, `instructor`, `image`, `category`, `description`, `capacity`, `enrolled`, `status`, `sessions: [{id,startAtUtc,endAtUtc}]`. Only non-cancelled courses and Confirmed bookings are included, ordered by first included session then ID. Booking instructor is the current tutor display name.

400 invalid range; 401 unauthenticated/invalid subject; 403 unsupported role; 503 unavailable/malformed/timed-out dependency. Upstream 401/403 are propagated. Failed composition does not return a misleading partial or empty schedule.

Implementation: `src/Gateway/TutorMatching.Gateway/Schedule/Application/ScheduleCompositionService.cs`. Dashboard calls `GatewayClient.listPersonalSchedule()`. No change to hold/confirm APIs or their ownership rules.
