using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Test_1125.DB;
using Test_1125.Models;

namespace Test_1125.ViewModels;

public partial class TeacherWindowViewModel : ViewModelBase
{
     private readonly TestRepository _testRepository;
    private readonly QuestionRepository _questionRepository;
    private readonly AnswerRepository _answerRepository;

    [ObservableProperty] private string _newTestTitle = string.Empty;
    [ObservableProperty] private string _newTestDescription = string.Empty;

    public ObservableCollection<Test> Tests { get; } = new();
    public ObservableCollection<QuestionFormViewModel> NewQuestions { get; } = new();

    public ICommand AddQuestionCommand { get; }
    public ICommand RemoveQuestionCommand { get; }
    public ICommand SaveTestCommand { get; }

    public TeacherWindowViewModel(TestRepository testRepository, QuestionRepository questionRepository, AnswerRepository answerRepository)
    {
        _testRepository = testRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;

        AddQuestionCommand = new RelayCommand(AddQuestion);
        RemoveQuestionCommand = new RelayCommand<QuestionFormViewModel>(RemoveQuestion);
        SaveTestCommand = new RelayCommand(SaveTest);

        LoadExistingTests();
    }

    private void LoadExistingTests()
    {
        Tests.Clear();
        var list = _testRepository.GetAll();
        foreach (var item in list) Tests.Add(item);
    }

    private void AddQuestion() => NewQuestions.Add(new QuestionFormViewModel());
    
    private void RemoveQuestion(QuestionFormViewModel? q) 
    {
        if (q != null) NewQuestions.Remove(q);
    }

    private void SaveTest()
    {
        if (string.IsNullOrWhiteSpace(NewTestTitle)) return;
        
        var test = new Test { Title = NewTestTitle, Description = NewTestDescription };
        int testId = _testRepository.Add(test);
        
        NewQuestions.Clear();
        LoadExistingTests();
    }
}

public partial class QuestionFormViewModel : ObservableObject
{
    [ObservableProperty] private string _questionText = string.Empty;
    [ObservableProperty] private int _typeIndex = 0;
    [ObservableProperty] private string _targetTextAnswer = string.Empty;
    
    public ObservableCollection<AnswerFormModel> Answers { get; } = new();
    public ICommand AddAnswerCommand { get; }

    public bool IsChoiceType => TypeIndex == 0 || TypeIndex == 1;
    public bool IsTextType => TypeIndex == 2;

    public QuestionFormViewModel()
    {
        AddAnswerCommand = new RelayCommand(() => Answers.Add(new AnswerFormModel()));
        Answers.Add(new AnswerFormModel());
    }
}

public partial class AnswerFormModel : ObservableObject
{
    [ObservableProperty] private string _text = string.Empty;
    [ObservableProperty] private bool _isCorrect;
    [ObservableProperty] private int _points = 1;
}
