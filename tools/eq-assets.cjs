// The folder with the prepared EverQuest files, by the same rule as Shared/EqPlace.cs: in the project, or in %APPDATA%\CampCheck
// where the project has none and that one has.
const fs = require('node:fs'), path = require('node:path');
const own = path.join(__dirname, '../eq-files/eq-assets'), shared = path.join(process.env.APPDATA || '', 'CampCheck', 'eq-assets');
module.exports = process.env.CAMPCHECK_EQ_ASSETS || (fs.existsSync(own) || !fs.existsSync(shared) ? own : shared);
