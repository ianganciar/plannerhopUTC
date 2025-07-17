namespace PlannerParaLideres.BlazorWasm.Services.RefreshServices;

public class RefreshService
{
    public event Action? OnRefreshRequested; // Evento para notificar a atualização

    public void RequestRefresh()
    {
        OnRefreshRequested?.Invoke(); // Chama todos os métodos que estão escutando
    }
}