using Parcial3_GaleriaMusical.Models;
using Parcial3_GaleriaMusical.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using CommunityToolkit.Maui.Views;

namespace Parcial3_GaleriaMusical.ViewModels
{
    internal class MusicPlayerViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        // Playlist
        public ObservableCollection<Song> Songs { get; set; }
        // Canción actual
        private Song currentSong;
        private int currentIndex = -1;
        public Song CurrentSong
        {
            get => currentSong;
            set
            {
                currentSong = value;
                OnPropertyChanged();
               OnPropertyChanged(nameof(CurrentSongDisplay));
            }
        }
        public string CurrentSongDisplay =>
        CurrentSong != null ? CurrentSong.DisplayText : "Ninguna canción seleccionada";
        // Estado de reproducción
        private bool isPlaying;
        public bool IsPlaying 
        {
            get => isPlaying;
            set
            {
                isPlaying = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PlayPauseIcon));
            }

        }
        public string PlayPauseIcon => IsPlaying ? " " : " ";
        // Source para MediaElement
        private string mediaSource;
        public string MediaSource
        {
            get => mediaSource;
            set
            {
                mediaSource = value;
                OnPropertyChanged();
            }
        }
        // Commands
        public ICommand PlayPauseCommand { get; set; }
        public ICommand StopCommand { get; set; }
        public ICommand SelectSongCommand { get; set; }
        public ICommand NextCommand { get; set; }

        // Reference al MediaElement (se asigna desde la View)
        private MediaElement mediaElement;
        public MusicPlayerViewModel()
        {
            Songs = new ObservableCollection<Song>
            {
                new Song { Title = "Canción 1", Artist = "Artista 1", FileName = "song1.mp3" },
                new Song { Title = "Canción 2", Artist = "Artista 2", FileName = "song2.mp3" },
                new Song { Title = "Canción 3", Artist = "Artista 3", FileName = "song3.mp3" }
            };
            PlayPauseCommand = new RelayCommand(PlayPause);
            StopCommand = new RelayCommand(Stop);
            SelectSongCommand = new RelayCommand<Song>(SelectSong);
            NextCommand = new RelayCommand(Next);
        }
        public void SetMediaElement(MediaElement element)
        {
            mediaElement = element;
            mediaElement.MediaEnded += OnMediaEnded!;
        }
        private void Next() 
        {   
                if (mediaElement == null || Songs.Count == 0) return;

                // avanzar índice
                currentIndex = (currentIndex + 1) % Songs.Count;

                // nueva canción
                CurrentSong = Songs[currentIndex];
                MediaSource = CurrentSong.FileName!;

                mediaElement.Stop(); // 🔥 recomendable
                mediaElement.Source = CommunityToolkit.Maui.Views.MediaSource.FromResource(MediaSource!);
                mediaElement.Play();

                IsPlaying = true;
        }
        private void PlayPause() 
        {
            if (mediaElement == null) return;
            if (IsPlaying)
            {
                mediaElement.Pause();
                IsPlaying = false;
            }
            else
            {
                mediaElement.Play();
                IsPlaying = true;
            }
        }
        private void Stop()
        {
            if (mediaElement == null) return;
            mediaElement.Stop();
            IsPlaying = false;
        }
        private void SelectSong(Song song)
        {
            if (song == null) return;
            CurrentSong = song;
            MediaSource = song.FileName!;
            currentIndex = Songs.IndexOf(song);
            // Auto-play cuando se selecciona
            if (mediaElement != null)
            {
                mediaElement.Source = CommunityToolkit.Maui.Views.MediaSource.FromResource(MediaSource!);
                mediaElement.Play();
                IsPlaying = true;
            }
        }
        private void OnMediaEnded(object sender, EventArgs e)
        {
            IsPlaying = false;
            // Opcional: reproducir siguiente canción
            Next();
        }
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
