using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Test_1125.DB;
using Test_1125.Models;
using Test_1125.Views;
using UserAnswer = Test_1125.Models.UserAnswer;

namespace Test_1125.ViewModels;

public partial class TestWindowViewModel : ViewModelBase
{
    private readonly QuestionRepository _questionRepository;
    private readonly AnswerRepository _answerRepository;
    private readonly ResultRepository _resultRepository;
    private readonly IServiceProvider _serviceProvider;
    
    private Test? _test;
    private User? _user;

    public string Username => _user?.Username ?? "Гость";

    [ObservableProperty] private List<Question> _questions = new();
    [ObservableProperty] private Question? _selectedQuestion;
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private List<Answer> _currentAnswers = new();
    
    [ObservableProperty] private bool _isSingleChoice;
    [ObservableProperty] private bool _isMultipleChoice;
    [ObservableProperty] private bool _isText;
    [ObservableProperty] private string _currentText = string.Empty;
    [ObservableProperty] private bool _allAnswerDone;

    private readonly Dictionary<int, List<Answer>> _answersCache = new();
    private readonly Dictionary<int, string> _textAnswersCache = new();
    private bool _isSwitchingQuestion = false;
    
    public TestWindowViewModel(QuestionRepository questionRepository, 
                               AnswerRepository answerRepository, 
                               ResultRepository resultRepository, 
                               IServiceProvider serviceProvider)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _resultRepository = resultRepository;
        _serviceProvider = serviceProvider;
    }
    
    public void Initialize(Test test, User user)
    {
        _test = test;
        _user = user;
        Title = test.Title;
        
        Questions = _questionRepository.GetQuestionsByTest(test);

        foreach (var q in Questions)
        {
            var answers = _answerRepository.GetAnswersByQuestionId(q.Id);
            _answersCache[q.Id] = answers;
            foreach (var answer in answers)
                answer.PropertyChanged += Answer_PropertyChanged;
        }

        if (Questions.Count > 0) SelectedQuestion = Questions[0];
        CheckAllAnswersDone();
    }

    private void Answer_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Answer.IsSelected))
        {
            if (IsSingleChoice && sender is Answer changedAnswer && changedAnswer.IsSelected)
            {
                foreach (var ans in CurrentAnswers.Where(a => a.Id != changedAnswer.Id))
                {
                    ans.PropertyChanged -= Answer_PropertyChanged;
                    ans.IsSelected = false;
                    ans.PropertyChanged += Answer_PropertyChanged;
                }
            }
            CheckAllAnswersDone();
        }
    }

    partial void OnSelectedQuestionChanging(Question value)
    {
        if (SelectedQuestion != null && IsText)
            _textAnswersCache[SelectedQuestion.Id] = CurrentText ?? string.Empty;
    }

    partial void OnSelectedQuestionChanged(Question value)
    {
        if (value == null) return;
        _isSwitchingQuestion = true;
        CurrentText = string.Empty;

        if (_answersCache.TryGetValue(value.Id, out var cachedAnswers))
            CurrentAnswers = cachedAnswers;
        else
        {
            CurrentAnswers = _answerRepository.GetAnswersByQuestionId(value.Id);
            _answersCache[value.Id] = CurrentAnswers;
        }

        IsSingleChoice = value.QuestionType.Id == 1;
        IsMultipleChoice = value.QuestionType.Id == 2;
        IsText = value.QuestionType.Id == 3;

        if (IsText && _textAnswersCache.TryGetValue(value.Id, out var savedText))
            CurrentText = savedText;

        _isSwitchingQuestion = false;
        CheckAllAnswersDone();
    }

    partial void OnCurrentTextChanged(string value)
    {
        if (_isSwitchingQuestion || SelectedQuestion == null || !IsText) return;
        _textAnswersCache[SelectedQuestion.Id] = value ?? string.Empty;
        CheckAllAnswersDone();
    }

    public void CheckAllAnswersDone()
    {
        int answeredCount = 0;
        foreach (var q in Questions)
        {
            if (q.QuestionType.Id == 1 || q.QuestionType.Id == 2)
            {
                if (_answersCache.TryGetValue(q.Id, out var answers) && answers.Any(a => a.IsSelected))
                    answeredCount++;
            }
            else if (q.QuestionType.Id == 3)
            {
                if (_textAnswersCache.TryGetValue(q.Id, out var text) && !string.IsNullOrWhiteSpace(text))
                    answeredCount++;
            }
        }
        AllAnswerDone = answeredCount == Questions.Count;
    }

    [RelayCommand]
    public void Previous()
    {
        if (SelectedQuestion == null) return;
        int index = Questions.IndexOf(SelectedQuestion);
        if (index > 0) SelectedQuestion = Questions[index - 1];
    }

    [RelayCommand]
    public void Next()
    {
        if (SelectedQuestion == null) return;
        int index = Questions.IndexOf(SelectedQuestion);
        if (index < Questions.Count - 1) SelectedQuestion = Questions[index + 1];
    }

    [RelayCommand]
    public void EndTest()
    {
        if (_test == null || _user == null) return;

        CheckAllAnswersDone();
        Result result = CalculateResult();
        _resultRepository.InsertResult(result); 
        
        var win = _serviceProvider.GetRequiredService<ResultWindow>();
        var vm = _serviceProvider.GetRequiredService<ResultWindowViewModel>();
        vm.Initialize(result, Title);
        win.DataContext = vm;
        win.Show();
    }

    private Result CalculateResult()
    {
        Result result = new() { Username = Username, UserId = _user!.Id, TestId = _test!.Id };
        int score = 0;
        foreach (var q in Questions)
        {
            if (!_answersCache.TryGetValue(q.Id, out var answers)) continue;
            var correctAnswers = answers.Where(a => a.IsCorrect).Select(a => a.Id).ToList();
            var selectedAnswers = answers.Where(a => a.IsSelected).Select(a => a.Id).ToList();
            
            if (q.QuestionType.Id == 1)
            {
                if (selectedAnswers.Count == 1 && correctAnswers.Contains(selectedAnswers[0])) score++;
            }
            else if (q.QuestionType.Id == 2)
            {
                if (selectedAnswers.OrderBy(x => x).SequenceEqual(correctAnswers.OrderBy(x => x))) score++;
            }
            else if (q.QuestionType.Id == 3)
            {
                if (_textAnswersCache.TryGetValue(q.Id, out var text))
                {
                    var correctText = answers.FirstOrDefault(a => a.IsCorrect)?.Text;
                    if (!string.IsNullOrWhiteSpace(correctText) && string.Equals(correctText.Trim(), text.Trim(), StringComparison.OrdinalIgnoreCase)) score++;
                }
            }
        }
        result.Score = score;
        result.MaxScore = Questions.Count;
        double percent = Questions.Count > 0 ? score * 100.0 / Questions.Count : 0;
        result.Grade = percent >= 90 ? "5 (Отлично)" : percent >= 70 ? "4 (Хорошо)" : percent >= 50 ? "3 (Удовлетворительно)" : "2 (Неудовлетворительно)";
        return result;
    }
}