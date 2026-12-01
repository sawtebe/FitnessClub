namespace FitnessClub.Mvvm;

// Жизненный цикл экрана: вызывается навигационным сервисом при переходе на страницу
public interface INavigationAware
{
    void OnNavigatedTo();
}
