using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySetLib;

namespace MySetWPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
/// 

public partial class MainWindow : Window
{
    Set<Student> _math = new Set<Student>();
    Set<Student> _phys = new Set<Student>();
    Set<Student> _hist = new Set<Student>();
    Set<Student> _biol = new Set<Student>();
    Set<Student> _prog = new Set<Student>();

    Set<Student> _man   = new Set<Student>();
    Set<Student> _woman = new Set<Student>();

    Dictionary<string, Set<Student>> allSets =new Dictionary<string, Set<Student>>();

    public MainWindow()
    {
        Student armen = new Student(1, "armen", Gender.Male);
        Student bob = new Student(4, "bob", Gender.Male);
        Student jack = new Student(5, "jack", Gender.Male);
        Student jon = new Student(7, "jon", Gender.Male);
        _man.AddRange(new Student[] { armen, bob, jack, jon });


        Student armenuhi = new Student(2, "armenuhi", Gender.Female);
        Student mareta = new Student(3, "mareta", Gender.Female);
        Student jenifer = new Student(6, "jenifer", Gender.Female);
        _woman.AddRange(new Student[] { armenuhi, mareta, jenifer });

        _math.AddRange(new Student[] { armen, armenuhi, bob });
        _phys.AddRange(new Student[] { armen, armenuhi, jack });
        _hist.AddRange(new Student[] { mareta, jenifer, jon });
        _biol.AddRange(new Student[] { bob, jack, jon });
        _prog.AddRange(new Student[] { armen, armenuhi, mareta, bob, jack, jon, jenifer });

        allSets.Add("Mathematicians", _math);
        allSets.Add("Physicists", _phys);
        allSets.Add("Historians", _hist);
        allSets.Add("Biologists", _biol);
        allSets.Add("Programmers", _prog);

        //unenal myus setery ev mer chashakov xmbavorumner avelacnel, voric heto dictionery allseti mej avelacnem men women bolor keywordnery voronq vor petq klinen
        //evaluationeri mej xmbery math fuz... avelacnel
        //button clichi jamanak ambboghjy petq e beri

        InitializeComponent();

        leftSet.ItemsSource = allSets.Keys;
        rightSet.ItemsSource = allSets.Keys;
        operation.ItemsSource = new string[] { "Union", "Intersection", "Difference", "Symmetric Difference" };


    }
  
    private void LeftSet_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (leftSet.SelectedItem == null) return;

        string name = leftSet.SelectedItem.ToString();
        var set = allSets[name];

        LeftMembers.ItemsSource = ToList(set);
    }

   private void EvaluateButton_Click(object sender, RoutedEventArgs e)
    {
        if (operation.SelectedItem == null) return;
        string oper = operation.SelectedItem.ToString();
        switch (oper)
        {
            case "Union":
                resultSet.ItemsSource = ToList(allSets[leftSet.SelectedItem.ToString()].Union(allSets[rightSet.SelectedItem.ToString()]));
                break;
            case "Intersection":
                resultSet.ItemsSource = ToList(allSets[leftSet.SelectedItem.ToString()].Intersection(allSets[rightSet.SelectedItem.ToString()]));
                break;
            case "Difference":
                resultSet.ItemsSource = ToList(allSets[leftSet.SelectedItem.ToString()].Difference(allSets[rightSet.SelectedItem.ToString()]));
                break;
            case "Symmetric Difference":
                resultSet.ItemsSource = ToList(allSets[leftSet.SelectedItem.ToString()].SymmetricDifference(allSets[rightSet.SelectedItem.ToString()]));
                break;
        }

    }
    private void RightSet_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (rightSet.SelectedItem == null) return;

        string name = rightSet.SelectedItem.ToString();
        var set = allSets[name];

        rightMembers.ItemsSource = ToList(set);
    }

    private List<Student> ToList(Set<Student> set)
    {
        List<Student> list = new List<Student>();
        foreach (var s in set)
        {
            list.Add(s);
        }
        return list;
    }
}
