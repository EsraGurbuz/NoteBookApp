using NoteApp.Models;
using System;
using System.Collections.Generic;

namespace NoteApp.Core.Interfaces
{
    public interface INoteService
    {
        // Save or update a single note
        void Save(Note note);

        // List all saved notes
        List<Note> GetAll();

        // Delete a note with a specific Id
        void Delete(Guid id);
    }
}