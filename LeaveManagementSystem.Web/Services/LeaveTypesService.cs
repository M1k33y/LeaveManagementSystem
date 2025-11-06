using AutoMapper;
using LeaveManagementSystem.Web.Data;
using LeaveManagementSystem.Web.Models.LeaveTypes;
using Microsoft.EntityFrameworkCore;
namespace LeaveManagementSystem.Web.Services;

public class LeaveTypesService(ApplicationDbContext context, IMapper mapper) : ILeaveTypesService
{
    private readonly ApplicationDbContext _context = context;
    private readonly IMapper _mapper = mapper;


    public async Task<List<LeaveTypeReadOnlyVM>> GetAll()
    {
        var data = await _context.LeaveTypes.ToListAsync();
        var viewData = _mapper.Map<List<LeaveTypeReadOnlyVM>>(data);

        return viewData;
    }

    public async Task<T?> Get<T>(int id) where T : class
    {
        var data = await _context.LeaveTypes.FirstOrDefaultAsync(l => l.Id == id);

        if (data == null)
            return null;

        var viewData = _mapper.Map<T>(data);
        return viewData;
    }

    public async Task Remove(int id)
    {
        var data = await _context.LeaveTypes.FirstOrDefaultAsync(l => l.Id == id);

        if (data != null)
        {

            _context.LeaveTypes.Remove(data);
            await _context.SaveChangesAsync();
        }
    }

    public async Task Edit(LeaveTypeEditVM model)
    {
        var leaveType = _mapper.Map<LeaveType>(model);
        _context.Update(leaveType);
        await _context.SaveChangesAsync();
    }

    public async Task Create(LeaveTypeCreateVM model)
    {
        var leaveType = _mapper.Map<LeaveType>(model);
        _context.Add(leaveType);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> CheckIfLeaveTypeExistsForEdit(LeaveTypeEditVM leaveTypeEdit)
    {
        var lowerName = leaveTypeEdit.Name.ToLower();
        return await _context.LeaveTypes.AnyAsync(lt => lt.Name.ToLower().Equals(lowerName) && lt.Id != leaveTypeEdit.Id);

    }
    public async Task<bool> CheckIfLeaveTypeExists(string name)
    {
        var lowerName = name.ToLower();
        return await _context.LeaveTypes.AnyAsync(lt => lt.Name.ToLower().Equals(lowerName));
    }

    public bool LeaveTypeExists(int id)
    {
        return _context.LeaveTypes.Any(e => e.Id == id);
    }

}
