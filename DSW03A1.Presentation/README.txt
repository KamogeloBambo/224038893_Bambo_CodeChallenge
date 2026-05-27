README - Workshop Booking System

1. How does your Data Access Layer skip invalid CSV records?
Each repository reads the CSV line by line using StreamReader. For every line it:
- Skips the header row and any blank lines
- Splits by comma and checks if there is 5 fields
- Checks that required string fields (ID, title/name, email, category) are not empty
- Validates the ID format using a Regex (W followed by digits for workshops, R followed by digits for registrations)
- For workshops: checks capacity parses as an integer greater than 0
- For workshops: checks status is exactly "Open" or "Closed"
- For registrations: checks status is exactly "Active" or "Cancelled"


2. How does your system calculate available workshop spaces?
Available spaces = Workshop.Capacity minus the count of registrations where
WorkshopId matches AND Status == "Active". This is calculated in
WorkshopService.GetAvailableSpaces() by receiving the full registrations
list and counting matching active records.

3. How does your system prevent duplicate registrations?
Before creating a new registration, RegistrationService.RegisterClient() checks
whether any existing registration has the same WorkshopId AND the same ClientEmail
AND a Status of "Active". If a match is found the
registration is rejected with an appropriate error message.

4. Explain how your Workshop ID and Registration ID generation works.
Both use the same approach: iterate over all existing records in memory, extract
the numeric portion of each ID (everything after the first character W or R),
parse it as an integer, and track the maximum value found. Invalid IDs that cannot
be parsed are safely ignored. The new ID is assigned max + 1). This guarantees uniqueness 
regardless of gaps or invalid entries already in the CSV.

5. Which part of your solution was the most difficult and why?
The most difficult part was handling the wide variety of invalid CSV records
robustly without crashing. The CSV files contain lines with missing fields,
non-numeric capacity, invalid status values, invalid ID formats, and extra fields.
Each case had to be caught and skipped individually while still allowing valid
records to load correctly. Getting the validation order right so that no single
bad value caused an unhandled exception required careful step-by-step checking
before any parsing was attempted.
