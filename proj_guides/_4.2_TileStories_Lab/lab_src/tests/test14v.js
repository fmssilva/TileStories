// test14v (Playwright + the installed Edge, about 4 min): node tests/test14v.js -> PASS/FAIL per check. Round P10.13 (the whole prototype fits
// together; calls 115, 178, 205): the matrix pass over the routes: A tour of the wall, a topic route, S5 the story route, your own route from My list, each row a console scene (world/matrix-scenes.js) played through its
// own control in every column (the four looks; Fun, Classic, Expert; Quick, Calm, Reduce Motion; text L; a detour and back; time moved;
// two phones). Each cell works, breaks (why) or is n/a (why); a "MATRIX" line per row carries the cells (_4.11 §7).
// [scene]  mx_tour, mx_topic, mx_story_route, mx_mine pass (no cell breaks).
// MUTATE=1 (the mutation "shown"): every row's part reported outside the phone: each scene turns red.
// (process.env.MUTATE is read by tests/mxlib.js)
require('./mxlib')('test14v', ['mx_tour', 'mx_topic', 'mx_story_route', 'mx_mine']);
