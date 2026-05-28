using AutoMapper;
using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using BusinessEntities.EComm.ResponseDTO;
using BusinessService.EComm.Interface;
using Repositories.EComm.Interface;

namespace BusinessService.EComm.Implementation
{
    public class UserTypeMasterService : IUserTypeMasterService
    {
        private readonly IUserTypeMasterRepository _iRepository;
        private readonly IMapper _mapper;

        public UserTypeMasterService(IUserTypeMasterRepository userTypeMasterRepository, IMapper mapper)
        {
            _iRepository = userTypeMasterRepository;
            _mapper = mapper;
        }
        public ApiResponse<long> Add(UserTypeMasterRequest viewModel)
        {
            var response = _iRepository.Add(viewModel);
            if (response.Value == -1)
            {
                return ApiResponse<long>.Failure("UserTypeMaster with same name already exists");
            }
            else if (response.Value == 2)
            {
                return ApiResponse<long>.Failure("You cannot add Admin and SuperAdmin user types");
            }
            return ApiResponse<long>.Success(response.Value);
        }

        public ApiResponse<long> Delete(long id)
        {
            var response = _iRepository.Delete(id);
            if(response.Value == -1)
            {
                return ApiResponse<long>.Failure("UserType master not found");
            }
            else if (response.Value == 2)
            {
                return ApiResponse<long>.Failure("Faild to delete userType Master due to database error");
            }
            return ApiResponse<long>.Success(response.Value);
        }

        public ApiResponse<IEnumerable<UserTypeMasterResponse>>GetAll(GetAllByUserId viewModle)
        {
            var response = _iRepository.GetAll(viewModle);
            if (response == null)
            {
                return ApiResponse<IEnumerable<UserTypeMasterResponse>>.Failure("No userType master found");
            }
            else
            {
                return ApiResponse<IEnumerable<UserTypeMasterResponse>>.Success(_mapper.Map<IEnumerable<UserTypeMasterResponse>>(response));
            }
        }

        public ApiResponse<UserTypeMasterResponse> GetById(long id)
        {
            var response = _iRepository.GetById(id);
            if (response == null)
            {
                return ApiResponse<UserTypeMasterResponse>.Failure("UserType master not found");
            }
            else
            {
                return ApiResponse<UserTypeMasterResponse>.Success(_mapper.Map<UserTypeMasterResponse>(response));
            }
        }

        public ApiResponse<long> Update(UserTypeMasterRequest viewModel)
        {
            var response = _iRepository.Update(viewModel);
            if (response.Value == -1)
            {
                return ApiResponse<long>.Failure("UserType master not found");
            }
            else if (response.Value == 2)
            {
                return ApiResponse<long>.Failure("You cannot add Admin and SuperAdmin user types");
            }
            return ApiResponse<long>.Success(response.Value);
        }
        public ApiResponse<IEnumerable<UserTypeMasterResponse>> GetAllUserRights(GetAllByUserId model)
        {
            var response = _iRepository.GetAllUserRights(model);

            if (response == null || !response.Any())
            {
                return ApiResponse<IEnumerable<UserTypeMasterResponse>>
                    .Failure("No user rights found");
            }

            return ApiResponse<IEnumerable<UserTypeMasterResponse>>
                .Success(_mapper.Map<IEnumerable<UserTypeMasterResponse>>(response));
        }

    }
}
