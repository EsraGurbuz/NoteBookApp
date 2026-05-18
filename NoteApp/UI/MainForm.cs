using System;
using System.Windows.Forms;
using NoteApp.Core.Interfaces;
using NoteApp.Models;
using NoteApp.Services;

namespace NoteApp.UI
{
    public partial class MainForm : Form
    {
        // Loose Coupling 
        private readonly INoteService _noteService;
        private Note _selectedNote;

        public MainForm()
        {
            InitializeComponent();

            // Dependency Injection
            _noteService = new JsonNoteService();
        }

        // Event triggered when the form is first opened.
        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshNoteList();
        }

        // Helper method to refresh the note list
        private void RefreshNoteList()
        {
            lstNotes.DataSource = null; // Reset the list
            lstNotes.DataSource = _noteService.GetAll();
            lstNotes.DisplayMember = "Title"; // Only show the note title in the list
            lstNotes.ValueMember = "Id";      // Keep the Id value in the background
        }

        // Event triggered when a note is selected from the list
        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotes.SelectedItem is Note selectedNote)
            {
                _selectedNote = selectedNote;
                txtTitle.Text = _selectedNote.Title;
                txtContent.Text = _selectedNote.Content;
            }
        }

        // Event triggered when the Save button is clicked
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a note title!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If no note is selected, create a new note; otherwise, update the existing one
            if (_selectedNote == null)
            {
                _selectedNote = new Note();
            }

            _selectedNote.Title = txtTitle.Text;
            _selectedNote.Content = txtContent.Text;
            _selectedNote.UpdatedAt = DateTime.Now;

            // Send the note to the service layer for saving
            _noteService.Save(_selectedNote);

            MessageBox.Show("Note saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearForm();
            RefreshNoteList();
        }

        // Event triggered when the Delete button is clicked
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedNote == null)
            {
                MessageBox.Show("Please select a note to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialogResult = MessageBox.Show("Are you sure you want to delete this note?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                _noteService.Delete(_selectedNote.Id);
                ClearForm();
                RefreshNoteList();
            }
        }

        // Event triggered when the New Note button is clicked
        private void btnNewNote_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Helper method to clear the form fields
        private void ClearForm()
        {
            _selectedNote = null;
            txtTitle.Clear();
            txtContent.Clear();
            lstNotes.ClearSelected();
        }
    }
}