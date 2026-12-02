using System;
using System.Collections.Generic;

namespace TileStories.Feedback
{
    // App > 1.7 Feedback, the file Apps/<Wall>/Data/app/feedback.json (app.schema.json "app.feedback"; the Lab's D.app.feedback).
    // The Feedback domain's record (Feedback/Runtime/Data); M2 reads only `metrics` (ConsentRule.Due and MaySend), `study` (which
    // consent words show) and `ages` (ConsentRule.AloneAge: who may say yes alone). The form service's key is in the build settings,
    // never here.
    [Serializable]
    public class FeedbackSettings
    {
        public string format = "app.feedback";
        public int version = 1;
        // Who may say yes alone (App > 1.7 > Who may say yes alone; the Lab's D.app.feedback.ages, round L2e); younger: the guardian's
        // consent, then the child's assent. A row shown only while the metrics are on (the index's first `when`)
        public FeedbackAges ages = new FeedbackAges();
        // The form service and its form's name (Web3Forms)
        public string endpoint_name = "";
        // Every card's foot: Suggest a correction, Add something
        public bool content = true;
        // When the visit's opinion is asked: "any" (a tour's or a route's end) | "route" | "never"
        public string ask = "any";
        // Study mode: the questionnaires after the stars, the experiments, the study's consent words
        public bool study;
        public bool sus = true;
        public bool ueqs = true;
        // Automatic metrics: On, after consent (the default) | Off (a wall with no analytics account)
        public bool metrics = true;
        public List<FeedbackExperiment> experiments = new List<FeedbackExperiment>();
    }

    // The ages from which a visitor consents alone: in study mode the study's (18, the research norm; the ethics approval may change it,
    // 13-21), else the metrics' (13, Portugal's digital consent age, Lei 58/2019; 13-18)
    [Serializable]
    public class FeedbackAges
    {
        public int study = 18;
        public int metrics = 13;
    }

    // One A/B experiment (study mode only): which of the framework's own options are compared
    [Serializable]
    public class FeedbackExperiment
    {
        public string id = "";
        // "presence" (Markers or Outlines) | "length" (Quick or Normal) | "style" (Premium or Playful)
        public string what = "";
        public bool on;
    }
}
