using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;


namespace ToirDesktop;

public class ApiService
{
    
    public static readonly ApiService Instance = new();

    private readonly HttpClient client;

     private static readonly JsonSerializerOptions JsonOpts = new()
        { PropertyNameCaseInsensitive = true };

    public string? AccessToken {get; private set;}
    public string? RefreshToken {get; private set;}
    public string? Role {get; private set;}

    private ApiService(string baseurl = "http://localhost:5333"){
        client = new HttpClient{ BaseAddress = new System.Uri(baseurl)};
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        try
        {
    
            var response = await client.PostAsJsonAsync("/auth/login", new loginRequest(email, password));

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthData>>(JsonOpts);

            if (result is null) return "Не удалось разобрать ответ от сервера";

            if (!result.success || result.data is null)
                return result.message ?? "Неверный login или пароль";

            AccessToken = result.data.AccessToken;
            RefreshToken = result.data.RefreshToken;
            Role = result.data.Role;

            client.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AccessToken);
            
            return null;
        }
        catch (HttpRequestException)
        {
            return "Сервер недоступен. Проверьте подключение";
        }
        catch (Exception ex)
        {
            return $"Ошибка - {ex.Message}";
        }
    }

    public async Task<User?> GetMe()
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<User>>("/users/me");
            return res?.data;
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    public async Task<DashboardKPI?> GetMainDashboardKPI()
    {
        try
        {
            var response = await client.GetFromJsonAsync<ApiResponse<DashboardKPI>>("/dashboard/kpi");
            return response?.data;
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    public async Task<ApiResponse<List<TableOrderResponse?>>> GetTableOrders()
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<TableOrderResponse?>>>("/dashboard/active-orders-master");
            return res;

        } catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }


    public async Task<List<EqTableItem?>> GetTableEq( string status, string searchStr)
    {
        // надо оптимизировать (можно строчку паттерна изменять в зависимости от условия)
        try
        {
            ApiResponse<List<EqTableItem?>> res = null;
            if (status != "все статусы" && searchStr != string.Empty)
            {
                res = await client.GetFromJsonAsync<ApiResponse<List<EqTableItem?>>>($"/equipment?eqStatus={status}&modelStr={searchStr}");
            }     
            else if (status != "все статусы" && searchStr == string.Empty)
            {
                res = await client.GetFromJsonAsync<ApiResponse<List<EqTableItem?>>>($"/equipment?eqStatus={status}");
            }
            else if (status == "все статусы" && searchStr != string.Empty)
            {
                res = await client.GetFromJsonAsync<ApiResponse<List<EqTableItem?>>>($"/equipment?modelStr={searchStr}");
            }  
            else if (status == "все статусы" && searchStr == string.Empty)
            {
                res = await client.GetFromJsonAsync<ApiResponse<List<EqTableItem?>>>("/equipment");
            }  
            return res?.data;
        }catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }




    public async Task<List<SheduleUpcomingTO?>> GetUpcomingTO()
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<SheduleUpcomingTO?>>>("/dashboard/upcoming-to");
            return res?.data;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
     
    }

    public async Task<HistoryCardTO> GetHistoryTo(int eqId)
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<HistoryCardTO?>>($"/dashboard/history-to/{eqId}");
            return res?.data;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
    
    public async Task<List<WorkOrder>?> GetWoByEq(int eqId)
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<WorkOrder>>?>($"/equipment/work-orders/{eqId}");
            return res?.data;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }


    public async Task<string?> DeleteEquipment(int eqId)
    {
        try
        {
            var response = await client.DeleteAsync("/equipment/"+eqId);
            var res = await response.Content.ReadFromJsonAsync<ApiResponse<object?>>(JsonOpts);
            return res.message;
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    public async Task<string?> PutEquipment(int eqId, EqRequest req)
    {
        try
        {
             var json = System.Text.Json.JsonSerializer.Serialize(req);
            Console.WriteLine($"PUT {eqId} body: {json}");

            var result = await client.PutAsJsonAsync("/equipment/"+eqId, req);
            var str = await result.Content.ReadAsStringAsync();
            return str;
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }


    public async Task<List<SheduleToItem>?> GetSheduleTo(sheduleFiltersRequest filters)
    {
        var path = "/Shedule-to/calendar-to";
        bool hasFirst = false;
        if (filters.status != "все статусы" && !String.IsNullOrWhiteSpace(filters.status))
        {
            if (!hasFirst)
            {
                path += $"?status={filters.status}";
                hasFirst = true;
            }
            else
            {
                path += $"&status={filters.status}";
            }
        }

        if (filters.typeTo != "все типы" && filters.typeTo is not null)
        {
            if (!hasFirst)
            {
                path += $"?typeTo={filters.typeTo}";
                hasFirst = true;
            }
            else
            {
                path += $"&typeTo={filters.typeTo}";
            }
        }

        if (filters.dateStart is not null)
        {
            var dateStart = filters.dateStart?.ToString("yyyy-MM-dd");
            if (!hasFirst)
            {
                path += $"?dateStart={dateStart}";
                hasFirst = true;
            }
            else
            {
                path += $"&dateStart={dateStart}";
            }
        }

        if (filters.dateEnd is not null)
        {
            var dateEnd = filters.dateEnd?.ToString("yyyy-MM-dd");
            if (!hasFirst)
            {
                path += $"?dateEnd={dateEnd}";
                hasFirst = true;
            }
            else
            {
                path += $"&dateEnd={dateEnd}";
            }
        }
        

        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<SheduleToItem>?>>(path);
            Console.WriteLine(res.data);
            return res.data;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    public async Task<string?> PostSheduleItemAsync(SheduleToRequest req)
    {
        try
        {
            var res = await client.PostAsJsonAsync("/Shedule-to", req);
            var str = await res.Content.ReadAsStringAsync();
            Console.WriteLine(str);
            return str;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }


    public async Task<ApiResponse<WorkOrder?>> PostWoBySheduleItem(WorkOrderRequest req, int sheduleId)
    {
        try
        {
            var res = await client.PostAsJsonAsync($"/Shedule-to/{sheduleId}/work-order", req, JsonOpts);
            var str = await res.Content.ReadFromJsonAsync<ApiResponse<WorkOrder?>>(JsonOpts);
            Console.WriteLine(str);
            return str;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

     public async Task<ApiResponse<WorkOrder?>> PostWoItem(FullWorkOrderRequest req)
    {
        try
        {
            var res = await client.PostAsJsonAsync($"/work-orders", req, JsonOpts);
            var str = await res.Content.ReadFromJsonAsync<ApiResponse<WorkOrder?>>(JsonOpts);
            Console.WriteLine(str);
            return str;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }


    
    public async Task<List<TypeToItem?>> GetTypesTo()
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<TypeToItem?>>>("/types-to");
            return res?.data;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
     
    }

    public async Task<List<Brigade?>> GetBrigades()
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<Brigade?>>>("/brigades");
            return res?.data;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
     
    }


    public async Task<ApiResponse<WorkOrder?>> PostEnterBrigade(int woId, int brigadeId)
    {
        try
        {
            var res = await client.PostAsJsonAsync($"/work-orders/{woId}/enter-brigade?brigadeId={brigadeId}", JsonOpts);
            var str = await res.Content.ReadFromJsonAsync<ApiResponse<WorkOrder?>>(JsonOpts);
            Console.WriteLine(str);
            return str;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }


    public async Task<ApiResponse<WorkOrder?>> PutCompleteWo(int woId)
    {
        try
        {
            var res = await client.PutAsJsonAsync($"/work-orders/{woId}/complete", JsonOpts);
            var str = await res.Content.ReadFromJsonAsync<ApiResponse<WorkOrder?>>(JsonOpts);
            Console.WriteLine(str);
            return str;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

     public async Task<ApiResponse<WorkOrder?>> PutCloseWo(int woId)
    {
        try
        {
            var res = await client.PutAsJsonAsync($"/work-orders/{woId}/close", JsonOpts);
            var str = await res.Content.ReadFromJsonAsync<ApiResponse<WorkOrder?>>(JsonOpts);
            Console.WriteLine(str);
            return str;
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }


    public async Task<List<MaterialRequest?>> GetOrderMatherial(int woId)
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<MaterialRequest?>>>("/matherial/work-order/" + woId);
            Console.WriteLine(res?.data);
            return res?.data;
            
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
     
    }

    public async Task<List<Materials?>> GetMaterials()
    {
        try
        {
            var res = await client.GetFromJsonAsync<ApiResponse<List<Materials?>>>("/matherial");
            Console.WriteLine(res?.data);
            return res?.data;
            
        } catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
     
    }
}
