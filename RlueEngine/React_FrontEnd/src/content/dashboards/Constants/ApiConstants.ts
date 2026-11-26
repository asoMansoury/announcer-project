const baseApi = "http://localhost:5173/api";

export const GetDetaulsAssemblyPath = "RuleBuilderInfra.Domain";
export const GetCategoryService = "BaseService";
export const GetDefaultServiceName = "CamparisonCalculator";
export const GetAllScannableEntitiesApi:string = `${baseApi}/Scanner/GetAllScannableEntities?entityCategoryCode=${GetDetaulsAssemblyPath}`;
export const GetPropertyPairsApi:string = `${baseApi}/Scanner/GetPropertyPairs/?entityCategoryCode=${GetDetaulsAssemblyPath}`;
export const GetAllRulesApi:string = `${baseApi}/Scanner/GetRules`;
export const ExecuteMethodByRuleEntityIDApi:string = `${baseApi}/Scanner/ExecuteMethodByRuleEntityID`;
export const GetBusinessServicesApi:string = `${baseApi}/Scanner/GetBusinessServices`;
export const SavingDynamicQueryApi:string = `${baseApi}/Scanner/SaveRule`;
export const DeleteRuleApi:string = `${baseApi}/Scanner/DeleteRule?ruleEntityID=`;
export const GetRuleByIdApi:string = `${baseApi}/Scanner/GetRuleById?ruleEntityID=`;
export const GenericDynamicQueryApi:string = `${baseApi}/Scanner/GenericDynamicQuery`;


export const GetAllFieldTypes:string = `${baseApi}/EngineData/GetAllFieldTypes`;
export const GetAllCondition:string = `${baseApi}/EngineData/GetAllCondition`;
export const GetOperatorsApi:string = `${baseApi}/EngineData/GetOperators?fileType=`;

export const GetDistinctMovieApi:string  =`${baseApi}/FakeData/GetMovies`;
export const GetDistinctProvinceApi:string  =`${baseApi}/FakeData/GetProvinces`;

export const TaxCalculateApi:string = `${baseApi}/Tax/TaxProvince`;

export const ExecuteMethodByNameApi:string = `${baseApi}/FakeData/ExecuteMethodByName`;



