/* The scenes' sound effects (call 113): the files under sfx/, each a Library record (lab_src/src/core/media.js: its source, licence, the
   prompt it was generated from); their generation log is sfx/<scene>/sfx.json. Loaded like music/tracks.js: from the page's folder or
   one up; it tells the page where the files are (SFXBASE). Unity: AudioClips in the wall's folder (Assets/Apps/<App>/Walls/<wall>/Audio/),
   referenced by the WallScene Timeline's Audio tracks. */
(function(){window.SFXBASE=(document.currentScript&&document.currentScript.src||"").replace(/sounds\.js.*$/,"")})();
