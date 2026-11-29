// test14x (Playwright + the installed Edge, about 4 min): node tests/test14x.js -> PASS/FAIL per check. Round P10.13 (the whole prototype fits
// together; calls 115, 178, 205): the matrix pass over the games, second half: the timeline sort, Guess the year, Which came first?, Where is this today?, each row a console scene (world/matrix-scenes.js) played through its
// own control in every column (the four looks; Fun, Classic, Expert; Quick, Calm, Reduce Motion; text L; a detour and back; time moved;
// two phones). Each cell works, breaks (why) or is n/a (why); a "MATRIX" line per row carries the cells (_4.11 §7).
// [scene]  mx_sort, mx_guess, mx_pairs, mx_today pass (no cell breaks).
// MUTATE=1 (the mutation "shown"): every row's part reported outside the phone: each scene turns red.
// (process.env.MUTATE is read by tests/mxlib.js)
require('./mxlib')('test14x', ['mx_sort', 'mx_guess', 'mx_pairs', 'mx_today']);
