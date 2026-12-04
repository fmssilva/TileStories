// The visitor gate: the only place a played effect's form is decided
using System;

namespace TileStories.Services
{
    // The gate's answer (the Lab's {form, how}): the form a look plays in, and its motion kind's cell (MotionRule.Of: Play, Fade,
    // Cut, Hold, Still, Off)
    public readonly struct EffectGate
    {
        public readonly EffectForm Form;
        public readonly MotionForm How;

        public EffectGate(EffectForm form, MotionForm how)
        {
            Form = form;
            How = how;
        }
    }

    // The visitor gate (the Lab's core/effects.js effectGate; Unity's EffectGateRule; EditorIndex app.policy.what-plays-at-once, "the
    // visitor gate (read only)"): the only place a played effect's form is decided. Reduce Motion, Calm, the look and the audience can
    // only pick a quieter form. It reads MotionRule's kind table at the resolved level and never decides "reduced" itself:
    //   - the motion kind's cell Play -> the level's form (Full, Calm or Reduced: a look that keeps playing takes that level's form);
    //   - Fade, Cut or Hold -> Reduced; Still or Off -> Still;
    //   - a floor (a form the look or the audience asks for at least) moves it right, never left;
    //   - a quieter form the look declares "still" is the still.
    // Pure: every input is an argument. A look of an unknown kind is an error, never a silent "full".
    public static class EffectGateRule
    {
        public static EffectGate Gate(EffectLookFacts look, MotionResolved motion, ReducedTransition reduced, EffectForm? floor = null)
        {
            var kind = EffectKinds.Find(look?.Kind) ?? throw new ArgumentException("effects: no kind \"" + look?.Kind + "\" (EffectKinds.All)");
            string mk = !string.IsNullOrEmpty(look.Motion) ? look.Motion : kind.Motion;
            var how = mk != null ? MotionRule.Of(mk, motion, reduced) : MotionForm.Play;
            var form = how == MotionForm.Play ? (motion.Reduce ? EffectForm.Reduced : motion.Calm ? EffectForm.Calm : EffectForm.Full)
                : how == MotionForm.Still || how == MotionForm.Off ? EffectForm.Still
                : EffectForm.Reduced;
            if (floor.HasValue && floor.Value > form)
            {
                form = floor.Value;
                if (how == MotionForm.Play)
                    how = form == EffectForm.Still ? MotionForm.Still
                        : form == EffectForm.Reduced ? (reduced == ReducedTransition.Cut ? MotionForm.Cut : MotionForm.Fade)
                        : MotionForm.Play;
            }
            if (form != EffectForm.Full && DeclOf(look, form).Kind == EffectFormKind.Still) form = EffectForm.Still;
            return new EffectGate(form, how);
        }

        // The look's declaration of a quieter form (Full and Still declare nothing)
        public static EffectFormDecl DeclOf(EffectLookFacts look, EffectForm form) =>
            form == EffectForm.Calm ? look.Calm ?? EffectFormDecl.Missing
            : form == EffectForm.Reduced ? look.Reduced ?? EffectFormDecl.Missing
            : EffectFormDecl.Missing;
    }
}
