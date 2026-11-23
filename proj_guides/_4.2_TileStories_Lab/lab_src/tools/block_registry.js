// The block registry read in Node (merge P6.1): src/blocks/registry.js run as the page runs it (data only), each kind's reach entry
// {kind, at, c, css, js, own} (its parts) beside the whole declaration (def). Readers: tools/block_check.js (the build), tests/reachcard.js
// (test11c, test11d), tests/test12c.js and tests/test12d.js. BLOCK_SRC=<dir> reads another copy of src/.
const fs = require('fs'), path = require('path'), vm = require('vm');
function readRegistry(src) {
  const ctx = {}; vm.createContext(ctx);
  vm.runInContext(fs.readFileSync(path.join(src, 'blocks', 'registry.js'), 'utf8'), ctx);
  const kinds = ctx.BLOCK_KINDS.map(d => Object.assign({ kind: d.key, def: d }, d.parts || {}));
  kinds.nestMax = ctx.BLOCK_NEST_MAX;
  return kinds;
}
module.exports = readRegistry(process.env.BLOCK_SRC || path.join(__dirname, '..', 'src'));
module.exports.readRegistry = readRegistry;
