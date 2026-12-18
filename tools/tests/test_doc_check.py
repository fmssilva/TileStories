"""Tests for tools/doc_check.py on a throwaway doc."""
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import doc_check as dc  # noqa: E402

BODY = "# D\nEstado: {state}\n\n## 1. Ecrã\n![agora](screens/a.jpg)\n- **Fica:** x\n- **Código:** x\n- **Editor:** x\n- **Dados:** x\n- **Prova:** x\n{extra}"


class DocCheck(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.dir = Path(self.tmp.name)
        (self.dir / "screens").mkdir()
        (self.dir / "screens" / "a.jpg").write_bytes(b"x")

    def tearDown(self):
        self.tmp.cleanup()

    def run_on(self, state="pronto", extra="", body=BODY):
        p = self.dir / "_d.md"
        p.write_text(body.format(state=state, extra=extra), encoding="utf-8")
        return dc.check(p)

    def test_clean(self):
        self.assertEqual(self.run_on(), [])

    def test_open_notes_block_ready_but_not_a_mockup(self):
        note = "### Notas\n> GUARDAR: isto substitui aquilo\n"
        self.assertEqual(self.run_on("maqueta", note), [])
        self.assertTrue(any("Notas" in x for x in self.run_on("pronto", note)))

    def test_two_current_images(self):
        self.assertTrue(any("2 imagens" in x for x in self.run_on(extra="![agora](screens/a.jpg)\n")))

    def test_missing_and_unused_images(self):
        (self.dir / "screens" / "old.jpg").write_bytes(b"x")
        hits = self.run_on(extra="![looks](screens/gone.jpg)\n")
        self.assertTrue(any("em falta" in x for x in hits))
        self.assertTrue(any("sem uso: screens/old.jpg" in x for x in hits))

    def test_history_words_and_missing_dimension(self):
        self.assertTrue(any("história" in x for x in self.run_on(extra="MD-688 substitui a MD-166\n")))
        self.assertTrue(any("Dados" in x for x in self.run_on(body=BODY.replace("- **Dados:** x\n", "- **Dados:**\n"))))


if __name__ == "__main__":
    unittest.main()
