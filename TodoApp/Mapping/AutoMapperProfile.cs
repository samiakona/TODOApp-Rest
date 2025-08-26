using AutoMapper;
using TodoApp.DTO;
using TodoApp.Entity;

namespace TodoApp.Mapping;
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Todo, TodoDto>().ReverseMap();
        CreateMap<CreateTodoDto, Todo>();
    }
}
