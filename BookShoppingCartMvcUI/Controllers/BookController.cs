using BookShoppingCartMvcUI.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookShoppingCartMvcUI.Controllers
{
    [Authorize(Roles = nameof(Roles.Admin))]
    public class BookController : Controller
    {
        private readonly IBookRepository _bookRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IFileService _fileService;

        public BookController(IBookRepository bookRepository, IGenreRepository genreRepository, IFileService fileService)
        {
            _bookRepository = bookRepository;
            _genreRepository = genreRepository;
            _fileService = fileService;
        }
        public async Task<IActionResult> Index()
        {
            var books = await _bookRepository.GetBooks();
            return View(books);
        }

        public async Task<IActionResult> AddBook()
        {
            var genreSelectList = (await _genreRepository.GetGenres()).Select(genre => new SelectListItem
            {
                Text = genre.GenreName,
                Value = genre.Id.ToString()
            });
            BookDTO bookToAdd = new() { GenreList = genreSelectList };
            return View(bookToAdd);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook(BookDTO bookToAdd)
        {
            var genreSelectList = (await _genreRepository.GetGenres()).Select(genre => new SelectListItem
            {
                Text = genre.GenreName,
                Value = genre.Id.ToString()
            });
            bookToAdd.GenreList = genreSelectList;

            if (!ModelState.IsValid)
                return View(bookToAdd);
            try
            {
                if(bookToAdd.ImageFile!= null)
                {
                    if(bookToAdd.ImageFile.Length>1 * 1024 * 1024)
                    {
                        throw new InvalidOperationException("Image file cannot exceed 1 MB");
                    }
                    string[] allowedExtensions = [".jpeg", ".jpg", ".png"];
                    string imageName = await _fileService.SaveFile(bookToAdd.ImageFile, allowedExtensions);
                    bookToAdd.Image = imageName;
                }

                Book book = new()
                {
                    Id = bookToAdd.Id,
                    Title = bookToAdd.Title,
                    Author = bookToAdd.Author,
                    Image = bookToAdd.Image,
                    GenreId = bookToAdd.GenreId,
                    Price = bookToAdd.Price,
                };
                await _bookRepository.AddBook(book);
                TempData["successMessage"] = "Book was added successfully";
                return RedirectToAction(nameof(AddBook));
            }
            catch(InvalidOperationException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(bookToAdd);
            }
            catch (FileNotFoundException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(bookToAdd);
            }
            catch(Exception ex)
            {
                TempData["errorMessage"] = "Error on saving data";
                return View(bookToAdd);
            }
        }

        public async Task<IActionResult> UpdateBook(int id)
        {
            var book = await _bookRepository.GetBookById(id);
            if(book == null)
            {
                TempData["errorMessage"] = $"Book with the given id {id} was not found"; ;
                return RedirectToAction(nameof(Index));
            }
            var genreSelectList = (await _genreRepository.GetGenres()).Select(genre => new SelectListItem
            {
                Text = genre.GenreName,
                Value = genre.Id.ToString(),
                Selected = genre.Id == book.GenreId
            });
            BookDTO bookToUpdate = new()
            {
                GenreList = genreSelectList,
                Title = book.Title,
                Author = book.Author,
                GenreId = book.GenreId,
                Price = book.Price,
                Image = book.Image
            };
            return View(bookToUpdate);
        }

        [HttpPost]
        public async Task<IActionResult> UodateBook(BookDTO bookToUpdate)
        {
            var genreSelectList = (await _genreRepository.GetGenres()).Select(genre => new SelectListItem
            {
                Text = genre.GenreName,
                Value = genre.Id.ToString(),
                Selected = genre.Id == bookToUpdate.GenreId
            });
            bookToUpdate.GenreList = genreSelectList;

            if(!ModelState.IsValid)
                return View(bookToUpdate);

            try
            {
                string oldImage = "";
                if(bookToUpdate.ImageFile != null)
                {
                    if(bookToUpdate.ImageFile.Length > 1 * 1024 * 1024)
                    {
                        throw new InvalidOperationException("Image file cannot exceed 1 MB");
                    }
                    string[] allowedExtensions = [".jpeg", ".jpg", ".png"];
                    string imageName = await _fileService.SaveFile(bookToUpdate.ImageFile, allowedExtensions);
                    
                    oldImage = bookToUpdate.Image;
                    bookToUpdate.Image = imageName;
                }
                Book book = new()
                {
                    Id = bookToUpdate.Id,
                    Title = bookToUpdate.Title,
                    Author = bookToUpdate.Author,
                    GenreId = bookToUpdate.GenreId,
                    Price = bookToUpdate.Price,
                    Image = bookToUpdate.Image
                };
                await _bookRepository.UpdateBook(book);

                if (!string.IsNullOrWhiteSpace(oldImage))
                {
                    _fileService.DeleteFile(oldImage);
                }
                TempData["successMessage"] = "Book was updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch(InvalidOperationException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(bookToUpdate);
            }
            catch(FileNotFoundException ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(bookToUpdate);
            }
            catch(Exception ex)
            {
                TempData["errorMessage"] = "Error in saving data";
                return View(bookToUpdate);
            }
        }

        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                var book = await _bookRepository.GetBookById(id);
                if (book == null)
                {
                    TempData["errorMessage"] = $"Book with the given id {id} was not found";
                }
                else
                {
                    await _bookRepository.DeleteBook(book);
                    if (!string.IsNullOrWhiteSpace(book.Image))
                    {
                        _fileService.DeleteFile(book.Image);
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["errorMessage"] = ex.Message;
            }
            catch (FileNotFoundException ex)
            {
                TempData["errorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Error on deleting data";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
