03 Laboratory Exercise 1

Purpose
Build a small .NET MAUI app that shows phone-number input, a live +63 preview, validation, and a small popup for errors.

What it does
•	User types in the Entry — the app keeps exactly what the user types (e.g. 09987654321).
•	Under the Entry a live visual preview shows the number formatted for the Philippines: +63 998-765-4321. This preview is only visual.
•	When user taps Dial, the app uses the clean local number (e.g. 09987654321) to dial.
•	If input is invalid (no digits or wrong format), a small popup appears: Invalid input -Please enter a valid phone number (OK).
•	If the device can’t call, a popup says the device cannot make calls.

How to test
•	Type 09987654321 > preview shows +63 998-765-4321 > press Dial > app attempts to call 09987654321.
•	Type any non number or leave blank > press Dial > small popup: Invalid input.
•	On a device without call support > popup: This device cannot make calls.

Note: Preview always uses +63. The Entry text itself is not changed while typing.
