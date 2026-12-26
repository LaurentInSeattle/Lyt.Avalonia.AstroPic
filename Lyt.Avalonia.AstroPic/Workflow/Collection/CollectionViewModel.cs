namespace Lyt.Avalonia.AstroPic.Workflow.Collection;

public sealed partial class CollectionViewModel : 
    ViewModel<CollectionView>,
    IRecipient<ToolbarCommandMessage>,
    IRecipient<ModelLoadedMessage>,
    IRecipient<CollectionChangedMessage>
{
    private readonly AstroPicModel astroPicModel;

    private bool loaded;
    private List<Tuple<Picture, byte[]>>? collectionThumbnails;

    public CollectionViewModel(AstroPicModel astroPicModel)
    {
        this.astroPicModel = astroPicModel;
        this.PictureViewModel = new PictureViewModel(this);
        this.DropViewModel = new DropViewModel();
        this.StatisticsViewModel = new StatisticsViewModel(this.astroPicModel);
        this.ThumbnailsPanelViewModel = new ThumbnailsPanelViewModel(this);
        this.Subscribe<ToolbarCommandMessage>();
        this.Subscribe<ModelLoadedMessage>();
        this.Subscribe<CollectionChangedMessage>();
    }

    [ObservableProperty]
    public partial ThumbnailsPanelViewModel ThumbnailsPanelViewModel { get; set; }

    [ObservableProperty]
    public partial DropViewModel DropViewModel { get; set; }

    [ObservableProperty]
    public partial StatisticsViewModel StatisticsViewModel { get; set; }

    [ObservableProperty]
    public partial PictureViewModel PictureViewModel { get; set; }

    public override void Activate(object? activationParameters) 
    {
        base.Activate(activationParameters);
        if (this.loaded)
        {
            this.UpdateSelection();
        }
    }

    public void Receive(ModelLoadedMessage _)
    {
        if (!this.loaded)
        {
            this.loaded = true;
            this.collectionThumbnails = this.astroPicModel.LoadCollectionThumbnails();
            this.ThumbnailsPanelViewModel.LoadThumnails(this.collectionThumbnails);
        }
        else
        {
            this.UpdateSelection();
        }
    }

    public void Receive(CollectionChangedMessage _)
    {
        this.loaded = false;
        this.Receive(new ModelLoadedMessage());
        this.UpdateSelection();
    }

    private void UpdateSelection()
        =>  Schedule.OnUiThread(
                200,
                () => 
                {
                    this.ThumbnailsPanelViewModel.UpdateSelection();
                    if ( this.ThumbnailsPanelViewModel.SelectedThumbnail is ThumbnailViewModel thumbnailViewModel)
                    {
                           this.Select(thumbnailViewModel.Metadata, thumbnailViewModel.ImageBytes);
                    }
                },
                DispatcherPriority.Background);

    public void Receive(ToolbarCommandMessage message) 
    {
        switch (message.Command)
        {
            case ToolbarCommandMessage.ToolbarCommand.CollectionSetWallpaper:
                this.PictureViewModel.SetWallpaper();
                break;

            case ToolbarCommandMessage.ToolbarCommand.RemoveFromCollection:
                this.PictureViewModel.RemoveFromCollection();
                break;

            case ToolbarCommandMessage.ToolbarCommand.CollectionSaveToDesktop:
                this.PictureViewModel.SaveToDesktop();
                break;

            // Ignore all other commands 
            default:
                break;
        }
    }

    internal void Select(PictureMetadata pictureMetadata, byte[] _)
    {
        // We receive the bytes of the thumbnail so we need to load the full image 
        bool showBadPicture = true;
        try
        {
            string? url = pictureMetadata.Url;
            if (!string.IsNullOrEmpty(url) &&
                this.astroPicModel.Pictures.TryGetValue(url, out Picture? maybePicture) &&
                maybePicture is Picture picture)
            {
                var fileManager = App.GetRequiredService<FileManagerModel>();
                var fileId = new FileId(FileManagerModel.Area.User, FileManagerModel.Kind.BinaryNoExtension, picture.ImageFilePath);
                if (fileManager.Exists(fileId))
                {
                    // Consider caching some of the images ? 
                    byte[] imageBytes = fileManager.LoadBinary<byte[]>(fileId);
                    if ((imageBytes != null) && (imageBytes.Length > 256))
                    {
                        this.PictureViewModel.Select(pictureMetadata, imageBytes);
                        showBadPicture = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }

        if (showBadPicture)
        {
            this.ShowBadPicture();
        }
    }

    internal bool Select(string path, byte[] imageBytes)
    {
        // Here we receive the bytes of the image dropped in the drop zone 
        try
        {
            PictureMetadata pictureMetadata = new ()
            {
                Provider = Service.ImageProviderKey.Personal,
                Date = DateTime.Now.Date,
                MediaType = MediaType.Image,
                Url = path,
            };

            this.PictureViewModel.Select(pictureMetadata, imageBytes);
            this.PictureViewModel.AddToCollection();
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            this.ShowBadPicture();
        }

        return false;
    }

    private void ShowBadPicture()
    {
        this.PictureViewModel.Title = this.Localize("Collection.BadPicture") ;
        this.Logger.Warning("Collection: Bad picture!"); 
    }
}
