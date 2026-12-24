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


class WorldLayersTable(unittest.TestCase):
    """U-WORLD-LAYERS-0: the 4b table of _app-tab.md equals WorldStackRule.Layers (names, order, «Por»)."""
    CS = 'Layers = new[] { new WorldLayerRow("Screen UI", LayerBy.Screen, "a", "b"), new WorldLayerRow("Lines", LayerBy.Band, "c", "d"), };'
    MD = ("  4b. **Camadas do mundo** x\n\n     | Camada | Por | Quem |\n     |---|---|---|\n"
          "     | UI de ecrã (`Screen UI`: barra) | ecrã | as páginas |\n     | Linhas (`Lines`) | faixa (7200) | `WorldLineView` |\n\n  5. x\n")

    def test_the_repo_table_equals_the_code(self):
        self.assertEqual([], dc.check_world_layers()[0])

    def test_equal_is_green(self):
        self.assertEqual([], dc.check_world_layers(self.MD, self.CS)[0])

    def test_a_planted_row_a_wrong_by_or_a_swapped_order_is_red(self):
        self.assertEqual(1, len(dc.check_world_layers(self.MD.replace("faixa (7200)", "profundidade"), self.CS)[0]))
        self.assertEqual(1, len(dc.check_world_layers(self.MD.replace("\n\n  5.", "\n     | Nova (`New layer`) | faixa | x |\n\n  5."), self.CS)[0]))
        swapped = self.CS.replace('"Screen UI", LayerBy.Screen', "X").replace('"Lines", LayerBy.Band', '"Screen UI", LayerBy.Screen').replace("X", '"Lines", LayerBy.Band')
        self.assertEqual(2, len(dc.check_world_layers(self.MD, swapped)[0]))


if __name__ == "__main__":
    unittest.main()
