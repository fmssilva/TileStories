package pt.tilestories.sessions;

import android.content.ClipData;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;

import java.util.ArrayList;

// The device's share sheet for the study's session files (Services/Runtime/Study/ISessionExport.cs calls it): one
// ACTION_SEND_MULTIPLE with a content URI per session file (served read-only by SessionFileProvider), a one-time read grant for
// whichever app the researcher picks, through the system chooser. Nothing is copied and no file leaves the app's own folder
// except through that grant.
public final class SessionShare {
    private SessionShare() { }

    // Open the share sheet for these session file names (names of files in the sessions folder); false when no name is a
    // session file that exists, or the sheet could not open
    public static boolean share(Context context, String[] names) {
        try {
            String authority = SessionFileProvider.authority(context);
            ArrayList<Uri> uris = new ArrayList<Uri>();
            for (String name : names) {
                if (SessionFileProvider.resolve(context, name) == null) continue;
                uris.add(new Uri.Builder().scheme("content").authority(authority).appendPath(name).build());
            }
            if (uris.isEmpty()) return false;

            Intent send = new Intent(Intent.ACTION_SEND_MULTIPLE);
            send.setType("text/plain");
            send.putParcelableArrayListExtra(Intent.EXTRA_STREAM, uris);
            ClipData clip = ClipData.newRawUri("sessions", uris.get(0));
            for (int i = 1; i < uris.size(); i++) clip.addItem(new ClipData.Item(uris.get(i)));
            send.setClipData(clip);
            send.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);

            Intent chooser = Intent.createChooser(send, "Export sessions");
            chooser.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
            context.startActivity(chooser);
            return true;
        } catch (Exception e) {
            return false;
        }
    }
}
