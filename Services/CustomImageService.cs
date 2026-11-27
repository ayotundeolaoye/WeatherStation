namespace WeatherStation.Services
{
    // Lets the user pick their own photo, and remembers it
    public static class CustomImageService
    {
        // Gives back where the saved photo is, or null if there isn't one
        public static string? GetImagePath()
        {
            string path = Preferences.Default.Get("CustomImagePath", "");

            if (path == "" || !File.Exists(path))
                return null;

            return path;
        }

        // Opens the file picker. Gives back true if a photo was picked and saved
        public static async Task<bool> PickImageAsync()
        {
            try
            {
                PickOptions options = new PickOptions();
                options.PickerTitle = "Choose a photo";
                options.FileTypes = FilePickerFileType.Images;

                FileResult? picked = await FilePicker.Default.PickAsync(options);

                // The user pressed cancel
                if (picked == null)
                    return false;

                // Copy the photo into the app's own folder, so it's still there after a restart.
                // It gets a new name each time, so the app never shows an old copy
                string newPath = Path.Combine(FileSystem.Current.AppDataDirectory,
                    "custom_image_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(picked.FileName));
                File.Copy(picked.FullPath, newPath);

                // Delete the old photo, then remember the new one
                RemoveImage();
                Preferences.Default.Set("CustomImagePath", newPath);

                return true;
            }
            catch (Exception)
            {
                // Something went wrong (e.g. the file couldn't be read)
                return false;
            }
        }

        // Deletes the saved photo and forgets it
        public static void RemoveImage()
        {
            string? oldPath = GetImagePath();

            if (oldPath != null)
            {
                try
                {
                    File.Delete(oldPath);
                }
                catch (Exception)
                {
                    // Couldn't delete it, but that's fine
                }
            }

            Preferences.Default.Remove("CustomImagePath");
        }
    }
}
