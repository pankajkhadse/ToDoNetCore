using ToDoApp.Data.models;
using ToDoApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Runtime.InteropServices;
using ToDoApp.DTO;
namespace ToDoApp.Services
{
    public class ToDoServices:IToDo
    {
        private readonly ToDoDbContext _DbContext;
        public ToDoServices(ToDoDbContext Context) {
            _DbContext = Context;
        }

        public async Task<ToDo> CreateToDo(ToDo todo)
        {
            await _DbContext.ToDoTable.AddAsync(todo);
            _DbContext.SaveChanges();
            
            return todo;

          
        }

        public void DeleteAll()
        {
            throw new NotImplementedException();
        }

        public async Task<ToDo> DeleteById(int id)
        {
           var result = await _DbContext.ToDoTable.FindAsync(id);
            if (result != null)
            {
                  _DbContext.ToDoTable.Remove(result);
                await _DbContext.SaveChangesAsync();
                return result;
            }

            return null;
        }

        public List<ToDo> GetAll()
        {
            return _DbContext.ToDoTable.AsNoTracking().ToList();
            
        }

        public async Task<ToDo> GetById(int id)
        {
          return  await _DbContext.ToDoTable.FirstOrDefaultAsync(e => e.Id == id);

        }

        public async Task<ToDo> UpdateByIdPut(int id, DataUpdateDTO data)
        {
           var result =  await _DbContext.ToDoTable.FindAsync(id);
            if(result ==null)
            {
                return null;
            }
            if (data.Title != null)
            {
                result.Title = data.Title;
            }
            if(data.Description != null)
            {
                result.Description = data.Description;
            }
              if(data.IsCompleted.HasValue)
            {
                result.IsCompleted = data.IsCompleted.Value;
            }
                
                
            await _DbContext.SaveChangesAsync();     
            return result;

            //throw new NotImplementedException();
        }
    }
}
