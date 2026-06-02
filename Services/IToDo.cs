using ToDoApp.Data.models;
using ToDoApp.DTO;
namespace ToDoApp.Services
    
{
    public interface IToDo
    {
        public List<ToDo> GetAll();
        public Task<ToDo> GetById(int id);

        public void DeleteAll();
        public Task<ToDo> DeleteById(int id);

     

        public Task<ToDo> UpdateByIdPut(int id , DataUpdateDTO data);

        public Task<ToDo> CreateToDo(ToDo todo);

    }
}
