using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetESOStatusBasedOnNEMSIS_Code
{
    public class NemsisLookupRepository
    {
        private readonly string _connectionString;

        public NemsisLookupRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<CompanyInfo?> GetCompanyInfoAsync(string code)
        {
            const string sql = @"   SELECT
                                        F.SourceValue      AS agencyCode,
                                        F.DestinationValue AS companyCode,
                                        C.BillToName       AS companyName
                                    FROM ESO_Medicount.dbo.FWK_c_ImportDefinitionFieldMappingValueConversion F
                                    LEFT JOIN ESO_Medicount.dbo.med_m_Company C
                                        ON C.CompanyCode = F.DestinationValue
                                    WHERE F.ImportCode = 'TESTX'
                                      AND F.DestinationField = 'TripTicket.CompanyCode'
                                      AND F.SourceValue=@Code";
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Code", code);
            await conn.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new CompanyInfo
                {
                    CompanyId = reader["agencyCode"]?.ToString() ?? "",                    
                    CompanyCode = reader["companyCode"]?.ToString() ?? "",
                    CompanyName = reader["companyName"]?.ToString() ?? ""
                };
            }
            return null;
        }    
        public async Task<Dictionary<string, NemsisCodeInfo>> LoadLookupCacheAsync()
        {
            var cache = new Dictionary<string, NemsisCodeInfo>();

            const string sql = @"
                                    SELECT
                                        GroupId,
                                        GroupName,
                                        Code,
                                        Description
                                    FROM dbo.tbl_NEMSIS_eOther_Info";

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand(sql, conn);

            await conn.OpenAsync();

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var item = new NemsisCodeInfo
                {
                    GroupId =
                        reader["GroupId"]?.ToString() ?? "",

                    GroupName =
                        reader["GroupName"]?.ToString() ?? "",

                    Code =
                        reader["Code"]?.ToString() ?? "",

                    Description =
                        reader["Description"]?.ToString() ?? ""
                };

                cache[item.Code] = item;
            }

            return cache;
        }
        
    }
}
