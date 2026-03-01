The StudentAPI currently has these endponts incorperated:
---
GET /students
Description: "Returns a list of all students in the database."
Response codes: 
"200 OK"
Returns all students
---
GET /students/{id}
Description: "Returns a single student by their ID"
Response codes: 
"200 OK"
Creates Student
"404 Not Found"
Returns Not Found if no student with the given ID exists
---
POST /students
Description: "Creates a new student"
Response codes: 
"200 OK"
Student created
"400 Bad Request"
Returns Bad Request if the input is invalid, for an example: "missing name, age that is less or equal to 0"
--
PUT /students/{id}
Description: "Updates all properties of a student"
Reponse codes:
"200 OK"
Updated student
"404 Not Found"
If no student with the given ID exists
---
PATCH /students/{id}
Description: "Updates only the name of a student"
Response codes:
"200 OK"
Updates student name
"404 Not Found"
If no student with the given ID exists
---
DELETE /students/{id}
Description: "Deletes a student by ID"
Response codes:
"200 OK"
If deletion was successful
"404 Not Found"
If no student with the given ID exists
---
