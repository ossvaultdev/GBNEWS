# DPRM: user guide

*[Français](fr/UserGuide.md) · [Description](Description.md)*

This guide goes from the first start to the exported file. The example uses the free test service `jsonplaceholder.typicode.com`, which needs no key.

## 1. Install and start DPRM

Take the installer of your system in [DPRM/Installation](../Installation/README.md): one file for Windows, Linux or macOS, which needs neither .NET nor administrator rights. Choose your language, click **Install**, then start DPRM from your desktop.

Your browser opens DPRM by itself. From the source code, with the .NET 11 SDK and from the root of the repository:

```
dotnet run --project DPRM\GBNews_PRJ1.csproj
```

The address is `http://localhost:5167`. The database is created at the first start.

## 2. Create an account and a workspace

1. Press **Create account**. The password needs at least 8 characters, with an uppercase letter, a lowercase letter and a digit.
2. Choose the language with **FR** or **EN**, at the top of the page.
3. In the left column, type the name of a workspace and press **ADD**. A name has 4 to 15 letters, digits, `-` or `_`.
4. Click a workspace to make it active. **REMOVE ACTIVE** deletes the active one with its data.

On a development build, **Automatic test login** opens a `TEST` workspace without a password. Never put such a build online.

## 3. Acquire data

Press **ADD NEW** and fill in the request.

![The form of a request](images/request.png)

| Field | What to write | Example |
| --- | --- | --- |
| **Name** | A short name; it starts the name of each table | `USERS` |
| **HTTP(S) URL** | The address of the API | `https://jsonplaceholder.typicode.com/users` |
| **Method** | GET to read data | `GET` |
| **Headers** | One `name:value` per line, for example for a key | `Accept:application/json` |
| **Query** | The parameters added to the address | `limit=50` |
| **Valid, Start and End key** | Notes kept with the request; they do not change the run | |

Press **SAVE**, then **EXECUTE** on the line of the request. **EXECUTE ALL** runs every request: up to four at the same time when they are all GET.

The result appears under the requests, with one tab for each table and the HTTP status of each request. A new run replaces it.

![The requests and the tables of the last execution](images/tables.png)

## 4. Transform the tables

Press **TRANSFORMATION**. You work on a copy: the acquired data does not change.

- **Rename**: press **RENAME** next to the tabs for the table, or under the name of a field.
- **Calculate**: press **FUNCTION** under a field, choose the calculation and, if you want to keep the original, write the name of a new field.
- **Work on the table**: press **FUNCTION** next to the tabs to filter, sort, group or cross it.
- **Delete**: tick rows, fields or **Delete the table**, then press **TRANSFORM**.

![A function on a table](images/function.png)

### Example: the city of each user

1. Open the tab `USERS / MAIN` and press **FUNCTION** next to the tabs.
2. Choose *Cross with a table, matching rows only (new table)*.
3. As the field, choose `address`. As the second table, choose `USERS / address`, and as its field, `KEY_LINK_ID`.
4. Press **APPLY**. A new tab holds each user with the street and the city.

If you run the requests again, DPRM keeps your changed tables and tells you that newer data exists. **RELOAD THE ACQUISITION** starts again from the new data, and your changes are lost.

When the tables are ready, press **VALIDATION**.

## 5. Export the result

Exploitation shows the validated tables.

1. Under **All the tables**, press **DATABASE**, **XML**, **JSON** or **CSV** to get every table in one file.
2. Or open the tab of a table and use its own buttons.

![The Exploitation page](images/exploitation.png)

A SQLite file opens in most database tools. A CSV file opens in a spreadsheet.

## 6. If something goes wrong

| What you see | What to do |
| --- | --- |
| *This answer holds no table* | The answer is not JSON or XML data. Check the address in a browser. |
| HTTP 401 or 403 | The service asks for a key. Add it in **Headers**. |
| The request stops after 30 seconds | Ask for less data with the parameters. |
| Exploitation says that no table is validated | Press **VALIDATION** in Transformation. |
| On Windows, SQLite does not load | Install the [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), then restart. |
