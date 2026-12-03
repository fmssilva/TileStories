package pt.tilestories.sessions;

import android.content.ContentProvider;
import android.content.ContentValues;
import android.content.Context;
import android.database.Cursor;
import android.database.MatrixCursor;
import android.net.Uri;
import android.os.ParcelFileDescriptor;
import android.provider.OpenableColumns;

import java.io.File;
import java.io.FileNotFoundException;
import java.util.List;
import java.util.regex.Pattern;

// A read-only window on the study's session files for the share sheet (SessionShare hands out content URIs of it). It serves only
// a file whose name is a session file's (the pattern below mirrors SessionLineRule.FileName and SessionIdRule's alphabet) and only
// from the app's own sessions folder (persistentDataPath/sessions: the external files folder, or the internal one when that is
// missing). Not exported: the app that receives the share gets a one-time read grant on each URI, nothing else. Never writes.
public final class SessionFileProvider extends ContentProvider {
    private static final String FOLDER = "sessions";
    private static final Pattern SESSION_FILE = Pattern.compile("tilestories-session-[ABCDEFGHJKMNPQRSTUVWXYZ23456789]{3}-[ABCDEFGHJKMNPQRSTUVWXYZ23456789]{3}\\.jsonl");

    // The authority this app's provider answers to (the manifest holds the same: applicationId + ".sessions")
    public static String authority(Context context) {
        return context.getPackageName() + ".sessions";
    }

    // Is name a session file's name (no folder part, no other file)?
    public static boolean isSessionFileName(String name) {
        return name != null && SESSION_FILE.matcher(name).matches();
    }

    // The session file called name in the app's sessions folder, or null (not a session file name, or no such file)
    public static File resolve(Context context, String name) {
        if (!isSessionFileName(name)) return null;
        File[] roots = { context.getExternalFilesDir(null), context.getFilesDir() };
        for (File root : roots) {
            if (root == null) continue;
            File file = new File(new File(root, FOLDER), name);
            if (file.isFile()) return file;
        }
        return null;
    }

    // The file a content URI of this provider names, or null: the URI must hold exactly one path segment
    private File fileOf(Uri uri) {
        List<String> segments = uri.getPathSegments();
        if (segments == null || segments.size() != 1) return null;
        return resolve(getContext(), segments.get(0));
    }

    @Override
    public boolean onCreate() {
        return true;
    }

    @Override
    public ParcelFileDescriptor openFile(Uri uri, String mode) throws FileNotFoundException {
        if (!"r".equals(mode)) throw new SecurityException("read only");
        File file = fileOf(uri);
        if (file == null) throw new FileNotFoundException("not a session file");
        return ParcelFileDescriptor.open(file, ParcelFileDescriptor.MODE_READ_ONLY);
    }

    // The file's display name and size, as a share target asks for them
    @Override
    public Cursor query(Uri uri, String[] projection, String selection, String[] selectionArgs, String sortOrder) {
        File file = fileOf(uri);
        if (file == null) return null;
        String[] columns = projection != null ? projection : new String[] { OpenableColumns.DISPLAY_NAME, OpenableColumns.SIZE };
        MatrixCursor cursor = new MatrixCursor(columns, 1);
        Object[] row = new Object[columns.length];
        for (int i = 0; i < columns.length; i++) {
            if (OpenableColumns.DISPLAY_NAME.equals(columns[i])) row[i] = file.getName();
            else if (OpenableColumns.SIZE.equals(columns[i])) row[i] = file.length();
        }
        cursor.addRow(row);
        return cursor;
    }

    @Override
    public String getType(Uri uri) {
        return "text/plain";
    }

    @Override
    public Uri insert(Uri uri, ContentValues values) {
        throw new UnsupportedOperationException("read only");
    }

    @Override
    public int delete(Uri uri, String selection, String[] selectionArgs) {
        throw new UnsupportedOperationException("read only");
    }

    @Override
    public int update(Uri uri, ContentValues values, String selection, String[] selectionArgs) {
        throw new UnsupportedOperationException("read only");
    }
}
