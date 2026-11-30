# Schedule-aware matching contract

GET /api/v1/search/available-tutors requires a Student JWT. Existing date, timezone, page and pageSize remain supported. subjectId is now optional (all subjects). Optional tutorId targets one profile; query filters name, biography or subject; sort=name orders alphabetically, otherwise earliest suitable slot then experience then ID.

Each returned slot is 60 minutes, starts on a UTC 30-minute grid, lies within the requested local day, is strictly in the future and begins within 90 days. Exclude confirmed bookings for both tutor and current student, non-cancelled tutor course sessions and the student's non-withdrawn enrolments in non-cancelled courses. Adjacent intervals are allowed. UTC instants, not displayed clock strings, are compared.

Tutor and Scheduling internal batch queries accept at most 100 tutor IDs and a positive range up to seven days. Student identity always comes from the forwarded authenticated principal, never a caller-supplied student ID. Internal responses expose only occupied intervals, not other students' identities. Course slot query is Student-only and is not routed publicly by YARP.

Filtering occurs before result pagination. Total counts tutors with at least one suitable slot, not the unfiltered directory. Fetch source pages in batches of 100, query busy intervals per batch, merge sorted busy intervals and sweep candidate slots. Complexity of conflict filtering is O(B log B + S log S), then O(B+S) for the sweep; B=busy intervals and S=candidate starts. Overall search still scans matching tutor pages; indexing/caching would be a separate scale improvement.

Dependency failures must not fall back to unverified availability: HTTP failures yield 503. A result is a snapshot, not a reservation. Redis temporary holds can still cause a subsequent hold request to fail; hold/confirm continue authoritative validation. External school/calendar events not stored in TutorMatching are not included.

Frontend: Fits my schedule checks the selected Vietnam calendar date, including when no subject is selected. Directory browsing is explicitly labelled as unchecked. During reload/failure, old cards are hidden. Booking passes tutorId and refreshes on window focus. Published profile availability is still labelled as published time blocks rather than bookable slots.

## Reproduce the isolated HTTP simulation

Run from the application checkout. These commands use a test-only signing key and do not access application databases. The simulation fixtures contain 101 tutors: all on the first source page are busy; only tutor 101 has a suitable interval.

Terminal 1:

```powershell
postman simulation run postman/simulations/matching.sim.yaml --proxy --proxy-port 5190 --no-history
```

Terminal 2 (environment variables apply only to this shell):

```powershell
$env:Jwt__Issuer='matching-tests'
$env:Jwt__Audience='matching-tests'
$env:Jwt__SigningKey='matching-tests-only-key-at-least-32-bytes'
$env:HTTP_PROXY='http://127.0.0.1:5190'
$env:NO_PROXY='localhost,127.0.0.1'
$env:Services__Tutor='http://tutor-service:8080'
$env:Services__Scheduling='http://scheduling-service:8080'
dotnet run --project src/Gateway/TutorMatching.Gateway --no-launch-profile --urls http://127.0.0.1:5189
```

Terminal 3:

```powershell
python scripts/verify-matching-simulation.py
```

Stop the two local servers afterwards. This verifies the real gateway over HTTP with Postman mocks, not production data or database constraints. CourseSlotQueryTests and BookingSlotQueryTests additionally execute the actual service endpoints using EF InMemory, covering cancelled courses/bookings, withdrawn enrolments, current-user isolation and invalid ranges. PostgreSQL translation and Redis runtime remain separate integration checks.

Deployment order: update Tutor and Scheduling before Gateway. Gateway fails closed if either dependency omits studentSlots; an old service response must not be interpreted as an empty personal schedule.
