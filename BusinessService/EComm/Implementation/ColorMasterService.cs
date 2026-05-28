

using AutoMapper;
using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using BusinessEntities.EComm.ResponseDTO;
using BusinessService.EComm.Interface;
using Repositories.EComm.Interface;

namespace BusinessService.EComm.Implementation
{
    public class ColorMasterService : IColorMasterService
    {
        public readonly IColorMasterRepository _colorMasterRepository;
        private readonly IMapper _mapper;
        public ColorMasterService(IColorMasterRepository colorMasterRepository, IMapper mapper)
        {
            _colorMasterRepository = colorMasterRepository;
            _mapper = mapper;
        }

        public ApiResponse<long> Add(ColorMasterRequest viewModel)
        {
            var response = _colorMasterRepository.Add(viewModel);
            if (response == null || response.Value == -1)
            {
                return ApiResponse<long>.Failure("Color master with same name already exists.");
            }            
            return ApiResponse<long>.Success(response.Value);
        }

        public ApiResponse<long> Delete(long id)
        {
            var response = _colorMasterRepository.Delete(id);
            if (response.Value == -1)
            {
                return ApiResponse<long>.Failure("Color master not found.");
            }            
            return ApiResponse<long>.Success(response.Value);
        }

        public ApiResponse<IEnumerable<ColorMasterResponse>> GetAll(GetAllByUserId viewModel)
        {
           var response = _colorMasterRepository.GetAll(viewModel);
            if (response == null)
            {
                return ApiResponse<IEnumerable<ColorMasterResponse>>.Failure("No color masters found.");
            }
            else
            {
                return ApiResponse<IEnumerable<ColorMasterResponse>>.Success(_mapper.Map<IEnumerable<ColorMasterResponse>>(response));
            }
        }

        public ApiResponse<ColorMasterResponse> GetById(long id)
        {
            var response = _colorMasterRepository.GetById(id);
            if (response == null)
            {
                return ApiResponse<ColorMasterResponse>.Failure("Color master not found.");
            }
            return ApiResponse<ColorMasterResponse>.Success(_mapper.Map<ColorMasterResponse>(response));
        }

        public ApiResponse<long> Update(ColorMasterRequest viewModel)
        {
            var response = _colorMasterRepository.Update(viewModel);
            if (response.Value == -1)
            {
                return ApiResponse<long>.Failure("Color master not found.");
            }            
            return ApiResponse<long>.Success(response.Value);
        }

    }
}
