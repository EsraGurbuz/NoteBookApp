using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using NoteApp.Core.Interfaces;
using NoteApp.Models;

namespace NoteApp.Services
{
    public class JsonNoteService : INoteService
    {
        // Notların kaydedileceği dosya yolu (Uygulamanın çalıştığı klasörde notes.json adında bir dosya)
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notes.json");

        // JSON serileştirme ayarları (Dosyanın insan tarafından okunabilir, düzgün girintili olması için)
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };

        public List<Note> GetAll()
        {
            // Eğer daha önce kaydedilmiş bir dosya yoksa, boş bir liste dön
            if (!File.Exists(_filePath))
            {
                return new List<Note>();
            }

            try
            {
                // Dosyadaki tüm metni oku
                string jsonString = File.ReadAllText(_filePath);

                // JSON metnini C# List<Note> nesnesine dönüştür (Deserialization)
                // Eğer dosya boşsa veya geçersizse null dönebilir, o durumda yeni liste oluştur (??)
                return JsonSerializer.Deserialize<List<Note>>(jsonString, _options) ?? new List<Note>();
            }
            catch (Exception)
            {
                // Dosya okuma sırasında bir hata oluşursa uygulamanın çökmemesi için boş liste dönüyoruz
                return new List<Note>();
            }
        }

        public void Save(Note note)
        {
            // Mevcut tüm notları diskten oku
            List<Note> notes = GetAll();

            // Gönderilen not listede zaten var mı diye Id üzerinden kontrol et
            int existingIndex = notes.FindIndex(n => n.Id == note.Id);

            if (existingIndex != -1)
            {
                // Not zaten varsa (Güncelleme işlemi yapılıyordur)
                note.UpdatedAt = DateTime.Now; // Güncellenme tarihini yenile
                notes[existingIndex] = note;    // Eski notun üzerine yaz
            }
            else
            {
                // Not ilk defa ekleniyordur (Yeni kayıt)
                notes.Add(note);
            }

            // Güncel listeyi JSON metnine dönüştür (Serialization)
            string jsonString = JsonSerializer.Serialize(notes, _options);

            // Metni dosyaya yaz (Dosya yoksa otomatik oluşturur, varsa üzerine yazar)
            File.WriteAllText(_filePath, jsonString);
        }

        public void Delete(Guid id)
        {
            // Mevcut notları getir
            List<Note> notes = GetAll();

            // Silinmek istenen notu Id ile bul
            Note noteToDelete = notes.Find(n => n.Id == id);

            if (noteToDelete != null)
            {
                // Notu listeden kaldır
                notes.Remove(noteToDelete);

                // Güncel listeyi tekrar dosyaya kaydet
                string jsonString = JsonSerializer.Serialize(notes, _options);
                File.WriteAllText(_filePath, jsonString);
            }
        }
    }
}
