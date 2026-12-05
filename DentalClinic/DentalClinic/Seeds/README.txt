SAMPLE DATA (SEEDS) FOR DentalClinicDB
======================================

This is made-up data for testing, training and demos. It is not about real people.
Do not leave it in the database the clinic uses for real patients: remove it first (see below).


HOW TO ADD IT
1. In SSMS, connect to the server (.\SQL2019) and run Database.sql first.
2. Open "00 Run all seeds.sql" and press F5 (Execute).
   Or run 01 to 12 one at a time, in number order. Both give the same result.
3. The Messages tab says "added" for each part.

Running it again is safe: parts that are already there are skipped.
Dates are counted from the day you run it, so there is always a queue for today,
items that expire soon, and sales from the last 3 months.


LOGINS (all use the password  Clinic@2026 )
  admin1, admin2, admin3          Admin
  staff01 to staff15              Staff   (staff16 and staff17 are disabled)
  dentist01 to dentist09          Dentist (dentist10 is disabled)
  70 patients                     firstname.lastname, for example the usernames on the Users table
Change these passwords, or remove the sample data, before the clinic uses the program for real.


WHAT IS ADDED
  01 Units            10 extra units (box, pack, tube...)
  02 Services        100 services with prices
  03 Discounts       100 coupons and sales (some running, some ended, some later, some disabled)
  04 Patients        100 patients (every 5th is a senior citizen, some are children)
  05 Users           100 logins (see above)
  06 Items           100 items: 50 consumables, 20 equipment, 30 retail
  07 Queue           130 visits (100 paid, 12 for billing, 5 in treatment, 9 waiting, 4 cancelled)
                     and 100 extra services added to visits
  08 Bills           100 paid bills and the services on them
  09 History         100 history records written by the dentists
  10 Patient files   100 small PDF files marked "SAMPLE DOCUMENT"
  11 Stock           stock in, items used, damaged items and corrections.
                     Some items are low, expiring soon or expired, so the alerts show.
  12 Sales          100 counter sales. Their stock is taken out of the inventory.

Everything is linked: bills belong to visits, visits to patients and dentists, sales to items,
and the stock left matches what was bought, used and sold. Discounts follow the program's rules
(Senior only for age 60 and up, coupons only while they were valid).


HOW TO REMOVE IT
Run "99 Remove seeds.sql". It deletes only the sample data and keeps everything else.
If real records were made that use sample data (for example a real bill for a sample patient),
it stops with an error and deletes nothing.

The table dbo.SeedRows remembers which rows are sample data. "99 Remove seeds.sql" deletes it too.
