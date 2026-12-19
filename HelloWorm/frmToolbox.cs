using ei8.Cortex.Coding;
using ei8.Cortex.Coding.d23;
using ei8.Cortex.Coding.d23.Math.Arithmetic;
using ei8.Cortex.Coding.d23.Math.Comparison;
using ei8.Cortex.Coding.d23.Math.Logic;
using ei8.Cortex.Coding.d23.Math.TruthTables;
using ei8.Cortex.Coding.d23.Sequences;
using ei8.Cortex.Library.Client;
using ei8.Cortex.Library.Client.Out;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.Design;
using WeifenLuo.WinFormsUI.Docking;

namespace ei8.Prototypes.HelloWorm
{
    public partial class frmToolbox : DockContent
    {
        private readonly IServiceProvider serviceProvider;
        private readonly ISelectionService selectionService;
        private readonly ISettingsService settingsService;
        private readonly INeuronQueryClient neuronQueryClient;

        public frmToolbox
        (
            IServiceProvider serviceProvider,
            ISelectionService selectionService,
            ISettingsService settingsService,
            INeuronQueryClient neuronQueryClient
        )
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            this.selectionService = selectionService;
            this.selectionService.SelectionChanged += this.SelectionService_SelectionChanged;

            this.settingsService = settingsService;
            this.neuronQueryClient = neuronQueryClient;

            this.HideOnClose = true;
        }

        private void SelectionService_SelectionChanged(object? sender, EventArgs e)
        {
            bool isDish = this.selectionService.PrimarySelection is Dish;
            this.tsbFood.Visible =
                this.tsbWorm.Visible =
                isDish;

            this.tslblNoUsableControls.Visible = !isDish;
        }

        private void tsbFood_Click(object sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is Dish d)
            {
                var newFood = this.serviceProvider.GetRequiredService<Food>();
                newFood.Initialize(
                    ExtensionMethods.CreateUnusedName(
                        (i) => $"{nameof(Food)}{i}",
                        (s) => d.Components.OfType<INamed>().Any(dcn => dcn.Name == s)
                    ),
                    d
                );
                d.Add(newFood);
            }
        }

        private async void tsbWorm_Click(object sender, EventArgs e)
        {
            if (
                this.selectionService.PrimarySelection is Dish dish &&
                this.settingsService.Mirrors != null
            )
            {
                string neuronQuery = InputBox.ShowDialog(
                    this, 
                    "neurUL Query", 
                    "Enter neurUL Query",
                    "http://fibona.cc/worm1/av8r/cortex/neurons?sortorder=1&sortby=1&pagesize=29&depth=5&direction=1"
                );
                if (!string.IsNullOrEmpty(neuronQuery) &&
                    neuronQuery.Contains('?') &&
                    QueryUrl.TryParse(neuronQuery, out QueryUrl queryUrl) &&
                    ei8.Cortex.Library.Common.NeuronQuery.TryParse(queryUrl.QueryString, out ei8.Cortex.Library.Common.NeuronQuery query)
                )
                {
                    var queryResult = await this.neuronQueryClient.GetNeurons(
                        queryUrl.AvatarUrl,
                        query,
                        "Guest"
                    );

                    var newWorm = this.serviceProvider.GetRequiredService<Worm>();
                    newWorm.Initialize(
                        ExtensionMethods.CreateUnusedName(
                            (i) => $"{nameof(Worm)}{i}",
                            (s) => dish.Components.OfType<INamed>().Any(dcn => dcn.Name == s)
                        ),
                        dish
                    );

                    newWorm.Load(queryResult.ToNetwork());
                    newWorm.Initialize(this.settingsService.Mirrors);
                    dish.Add(newWorm);
                }
            }
        }

        private void tsbWorksheet_Click(object sender, EventArgs e)
        {
            if (this.selectionService.PrimarySelection is Dish dish)
            {
                string[] options = 
                [
                    "1 - Logic Gates",
                    "2 - Addition - Fast",
                    "3 - Subtraction",
                    "4 - Next",
                    "5 - Biphasic Next",
                    "6 - Addition - Sequential",
                    "7 - Addition - Dynamic",
                    "8 - Multiplication",
                    "9 - Multiplication - Dynamic",
                    "10 - Less Than",
                    "11 - Comparator",
                    "12 - Division",
                    "13 - Subtraction - Dynamic",
                    "14 - Division - Dynamic"
                ];
                string option = InputBox.ShowDialog(
                    this,
                    "Select Worksheet Type",
                    string.Join
                    (
                        Environment.NewLine,
                        options
                    ), 
                    string.Empty
                );

                var sheet = this.serviceProvider.GetRequiredService<Worksheet>();
                if (!string.IsNullOrWhiteSpace(option))
                {
                    int createParameter = 1;
                    switch (option)
                    {
                        case "1":
                            sheet.Load(frmToolbox.CreateLogicGates());
                            break;
                        case "2":
                            createParameter = int.Parse(InputBox.ShowDialog(this, "Number of digit(s)", "Enter number of digit(s):", "1"));
                            ArgumentOutOfRangeException.ThrowIfLessThan(createParameter, 1);
                            sheet.Load(frmToolbox.CreateAdders(createParameter));
                            break;
                        case "3":
                            createParameter = int.Parse(InputBox.ShowDialog(this, "Number of digit(s)", "Enter number of digit(s):", "1"));
                            ArgumentOutOfRangeException.ThrowIfLessThan(createParameter, 1);
                            sheet.Load(frmToolbox.CreateSubtractors(createParameter));
                            break;
                        case "4":
                            createParameter = int.Parse(InputBox.ShowDialog(this, "Number of next(s)", "Enter number of next(s):", "1"));
                            ArgumentOutOfRangeException.ThrowIfLessThan(createParameter, 1);
                            sheet.Load(frmToolbox.CreateNexts(createParameter));
                            break;
                        case "5":
                            sheet.Load(frmToolbox.CreateBiphasicNexts(4));
                            break;
                        case "6":
                            createParameter = int.Parse(InputBox.ShowDialog(this, "Number of digit(s)", "Enter number of digit(s):", "1"));
                            ArgumentOutOfRangeException.ThrowIfLessThan(createParameter, 1);
                            sheet.Load(frmToolbox.CreateSequentialAdders(createParameter));
                            break;
                        case "7":
                            sheet.Load(frmToolbox.CreateDynamicAdder());
                            break;
                        case "8":
                            sheet.Load(frmToolbox.CreateMultiplier());
                            break;
                        case "9":
                            sheet.Load(frmToolbox.CreateDynamicMultiplier());
                            break;
                        case "10":
                            sheet.Load(frmToolbox.CreateLessThan());
                            break;
                        case "11":
                            sheet.Load(frmToolbox.CreateComparator());
                            break;
                        case "12":
                            sheet.Load(frmToolbox.CreateDivider());
                            break;
                        case "13":
                            sheet.Load(frmToolbox.CreateDynamicSubtractor());
                            break;
                        case "14":
                            sheet.Load(frmToolbox.CreateDynamicDivider());
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(option));
                    }
                }

                var optionName = options[int.Parse(option) - 1];
                sheet.Initialize(
                    ExtensionMethods.CreateUnusedName(
                        (i) => $"{nameof(Worksheet)}{i} ({optionName.Substring(optionName.IndexOf('-') + 2)})",
                        (s) => dish.Components.OfType<INamed>().Any(dcn => dcn.Name == s)
                    ),
                    dish
                );
                sheet.Initialize(this.settingsService.Mirrors);
                dish.Add(sheet);
            }
        }

        internal static ReadOnlyNetwork CreateDynamicSubtractor()
        {
            Network net = new();

            if
            (
                BinaryNeuronParameter.TryCreate(out var precedingBorrow, nameof(Subtractor) + 1) &&
                Subtractor.TryCreate
                (
                    out var a,
                    Subtractor.CreateDefaultParameters
                    (
                        precedingBorrow,
                        0
                    ),
                    new(),
                    parameterExpression: nameof(Subtractor) + 1
                )
            )
            {
                net.AddReplaceItems(a);
            }

            return net;
        }

        internal static ReadOnlyNetwork CreateDynamicDivider()
        {
            Network net = new();

            string comparatorPrefix = nameof(Comparator) + 1;
            string subtractorPrefix = nameof(Subtractor) + 1;
            if
            (
                Divider.TryCreate
                (
                    out var d,
                    Divider.CreateDefaultParameters(),
                    new(),
                    parameterExpression: nameof(Divider) + 1
                ) &&
                BinaryNeuronParameter.TryCreate(out var comparand1, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var comparand2, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var areEqual, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var isLessThan, comparatorPrefix) &&
                BinaryNeuronParameter.TryCreate(out var isGreaterThan, comparatorPrefix) &&
                Comparator.TryCreate
                (
                    out var COMPARATOR___Comparand1__Comparand2,
                    new(new(comparand1, comparand2), new(areEqual, isLessThan, isGreaterThan)),
                    new(InterneuronTagInfo.CreateByCommonTagPrefix(comparatorPrefix, 2))
                ) &&
                Multiplier.TryCreate
                (
                    out var m,
                    Multiplier.CreateDefaultParameters(),
                    new(),
                    parameterExpression: nameof(Multiplier) + 1
                ) &&
                BinaryNeuronParameter.TryCreate(out var precedingBorrow, subtractorPrefix) &&
                Subtractor.TryCreate
                (
                    out var s,
                    Subtractor.CreateDefaultParameters
                    (
                        precedingBorrow,
                        0
                    ),
                    new(),
                    parameterExpression: subtractorPrefix
                ) &&
                DynamicDivider.TryCreate
                (
                    out var dd,
                    d,
                    COMPARATOR___Comparand1__Comparand2,
                    m,
                    s,
                    nameof(DynamicDivider) + 1
                )
            )
            {
                net.AddReplaceItems(dd);
            }

            return net;
        }

        private static ReadOnlyNetwork CreateDivider()
        {
            Network net = new();

            if
            (
                Divider.TryCreate
                (
                    out var d,
                    Divider.CreateDefaultParameters(),
                    new(),
                    parameterExpression: nameof(Divider) + 1
                )
            )
            {
                net.AddReplaceItems(d);
            }

            return net;
        }

        private static ReadOnlyNetwork CreateComparator()
        {
            Network net = new();
            var tagPrefix = nameof(Comparator) + 1;
            if
            (
                BinaryNeuronParameter.TryCreate(out var input1, tagPrefix) &&
                BinaryNeuronParameter.TryCreate(out var input2, tagPrefix) &&
                BinaryNeuronParameter.TryCreate(out var areEqual, tagPrefix) &&
                BinaryNeuronParameter.TryCreate(out var isLessThan, tagPrefix) &&
                BinaryNeuronParameter.TryCreate(out var isGreaterThan, tagPrefix) &&
                Comparator.TryCreate
                (
                    out var COMPARATOR___Input1__Input2,
                    new(new(input1, input2), new(areEqual, isLessThan, isGreaterThan)),
                    new(InterneuronTagInfo.CreateByCommonTagPrefix(tagPrefix, 2))
                )
            )
            {
                net.AddReplaceItems(COMPARATOR___Input1__Input2);
            }

            return net;
        }

        private static ReadOnlyNetwork CreateLessThan()
        {
            Network net = new();
            var tagPrefix = nameof(LessThan) + 1;
            if
            (
                BinaryNeuronParameter.TryCreate(out var input1, tagPrefix) &&
                BinaryNeuronParameter.TryCreate(out var input2, tagPrefix) &&
                BinaryNeuronParameter.TryCreate(out var result, tagPrefix) &&
                LessThan.TryCreate
                (
                    out var LESSTHAN___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    new(InterneuronTagInfo.CreateByCommonTagPrefix(tagPrefix, 2))
                )
            )
            {
                net.AddReplaceItems(LESSTHAN___Input1__Input2);
            }

            return net;
        }

        private static ReadOnlyNetwork CreateSequentialAdders(int last)
        {
            Network net = new();

            Adder.ParameterInfo? adderParameters = null;

            if (
                BinaryNeuronParameter.TryCreate(out var precedingCarryOver) &&
                BinaryNeuronParameter.TryCreate(out var addend1) &&
                BinaryNeuronParameter.TryCreate(out var addend2) &&
                BinaryNeuronParameter.TryCreate(out var sum) &&
                BinaryNeuronParameter.TryCreate(out var carryOver) &&
                UnaryNeuronParameter.TryCreate(out var NEXT) &&
                UnaryNeuronParameter.TryCreate(out var currentDigit, parameterExpression: "digit1") &&
                Adder.TryCreate
                (
                    out var adder,
                    Adder.CreateDefaultParameters
                    (
                        precedingCarryOver, 
                        0
                    ),
                    new(string.Empty)
                )
            )
            {
                Next.ParameterInfo? biphasicNextParameters = null;
                Next.InterneuronSet? previousInterneurons = null;
                var inputStrength = 0.25f;

                for (int i = 2; i <= last; i++)
                {
                    if
                    (
                        (
                            adderParameters =
                                new
                                (
                                    new
                                    (
                                        addend1,
                                        addend2,
                                        precedingCarryOver
                                    ),
                                    new
                                    (
                                        sum,
                                        carryOver
                                    )
                                )
                        ) != null &&
                        UnaryNeuronParameter.TryCreate(out var nextDigit, parameterExpression: "digit" + i) &&
                        (
                            biphasicNextParameters =
                                new
                                (
                                    new
                                    (
                                        NEXT,
                                        currentDigit
                                    ),
                                    new
                                    (
                                        nextDigit
                                    )
                                )
                        ) != null &&
                        currentDigit.VariableInfo != null &&
                        Next.TryCreate
                        (
                            out var next,
                            biphasicNextParameters,
                            inputStrength,
                            previousInterneurons,
                            $"{nameof(NEXT)}___{currentDigit.VariableInfo.Inputs.Single()}"
                        ) &&
                        SequentialAdder.TryCreate
                        (
                            out var sequentialAdder,
                            next,
                            adder,
                            inputStrength
                        )
                    )
                    { 
                        net.AddReplaceItems(sequentialAdder);
                        currentDigit = nextDigit;
                        previousInterneurons = sequentialAdder.Next.Interneurons;
                    }
                }
            }

            return net;
        }

        private static ReadOnlyNetwork CreateBiphasicNexts(int last)
        {
            Network net = new();

            if (
                UnaryNeuronParameter.TryCreate(out var NEXT) &&
                UnaryNeuronParameter.TryCreate(out var currentStep, parameterExpression: "step0")
            )
            {
                BiphasicNext.InterneuronSet? previousInterneurons = null;
                for (int i = 1; i <= last; i++)
                {
                    if (
                        UnaryNeuronParameter.TryCreate(out var nextStep, parameterExpression: "step" + i) &&
                        currentStep.VariableInfo != null &&
                        BiphasicNext.TryCreate(
                            out var n,
                            new(new(NEXT, currentStep), new(nextStep)),
                            0.5f,
                            previousInterneurons,
                            parameterExpression: 
                                $"{nameof(NEXT)}___{currentStep.VariableInfo.Inputs.Single()}"
                        )
                    )
                    {
                        net.AddReplaceItems(n);
                        currentStep = nextStep;
                        previousInterneurons = n.Interneurons;
                    }
                }
            }

            return net;
        }

        private static ReadOnlyNetwork CreateNexts(int last)
        {
            Network net = new();

            if (
                UnaryNeuronParameter.TryCreate(out var NEXT) &&
                UnaryNeuronParameter.TryCreate(out var currentStep, parameterExpression: "step0")
            )
            {
                Next.InterneuronSet? previousInterneurons = null;
                for (int i = 1; i <= last; i++)
                {
                    if (
                        UnaryNeuronParameter.TryCreate(out var nextStep, parameterExpression: "step" + i) &&
                        currentStep.VariableInfo != null &&
                        Next.TryCreate(
                            out var n,
                            new(new(NEXT, currentStep), new(nextStep)),
                            0.5f,
                            previousInterneurons,
                            $"{nameof(NEXT)}___{currentStep.VariableInfo.Inputs.Single()}"
                        )
                    )
                    {
                        net.AddReplaceItems(n);
                        currentStep = nextStep;
                        previousInterneurons = n.Interneurons;
                    }
                }
            }

            return net;
        }

        private static ReadOnlyNetwork CreateLogicGates()
        {
            Network net = new();

            var input1 = BinaryNeuronParameter.Create("Input1", Boolean.TrueString.ToUpper(), Boolean.FalseString.ToUpper());
            var input2 = BinaryNeuronParameter.Create("Input2", Boolean.TrueString.ToUpper(), Boolean.FalseString.ToUpper());

            if (
                BinaryNeuronParameter.TryCreate(out var result, trueString: Boolean.TrueString.ToUpper(), falseString: Boolean.FalseString.ToUpper()) && // rotateConfig);
                NetworkHelper.TryCreateNeuron(out var NOT) &&
                NetworkHelper.TryCreateNeuron(out var AND) &&
                NetworkHelper.TryCreateNeuron(out var OR) &&
                NetworkHelper.TryCreateNeuron(out var NAND) &&
                NetworkHelper.TryCreateNeuron(out var NOR) &&
                NetworkHelper.TryCreateNeuron(out var XOR) &&
                NetworkHelper.TryCreateNeuron(out var XNOR) &&
                NetworkHelper.TryCreateNeuron(out var IMPLY) &&
                NetworkHelper.TryCreateNeuron(out var NIMPLY) &&
                NotGate.TryCreate
                (
                    out var NOT___Input1,
                    new(new(input1), new(result)),
                    additionalInputNeurons: new(NOT)
                ) &&
                NotGate.TryCreate(
                    out var NOT___Input2,
                    new(new(input2), new(result)),
                    additionalInputNeurons: new(NOT)
                ) &&
                AndGate.TryCreate(
                    out var AND___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(AND)
                ) &&
                OrGate.TryCreate(
                    out var OR___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(OR)
                    ) &&
                NandGate.TryCreate(
                    out var NAND___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(NAND)
                ) &&
                NorGate.TryCreate(
                    out var NOR___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(NOR)
                ) &&
                XorGate.TryCreate(
                    out var XOR___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(XOR)
                ) &&
                XnorGate.TryCreate(
                    out var XNOR___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(XNOR)
                ) &&
                ImplyGate.TryCreate(
                    out var IMPLY___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(IMPLY)
                ) &&
                NimplyGate.TryCreate(
                    out var NIMPLY___Input1__Input2,
                    new(new(input1, input2), new(result)),
                    additionalInputNeurons: new(NIMPLY)
                )
            )
            {
                // "Nothing is True, Everything is permitted"
                net.AddReplaceItems(
                    [
                        result,
                        NOT___Input1,
                        NOT___Input2,
                        AND___Input1__Input2,
                        OR___Input1__Input2,
                        NAND___Input1__Input2,
                        NOR___Input1__Input2,
                        XOR___Input1__Input2,
                        XNOR___Input1__Input2,
                        IMPLY___Input1__Input2,
                        NIMPLY___Input1__Input2,
                        input1,
                        input2
                    ]
                );
                net.AddReplaceItems(
                    [
                        NOT,
                        AND,
                        OR,
                        NAND,
                        NOR,
                        XOR,
                        XNOR,
                        IMPLY,
                        NIMPLY
                    ]
                );
            }
            return net;
        }

        private static ReadOnlyNetwork CreateAdders(int count)
        {
            Network net = new();
            BinaryNeuronParameter? precedingCarryOver = null;
            VariableInfo? precedingVariableInfo = null;
            for (int i = 0; i < count; i++)
            {
                if 
                (
                    Adder.TryCreate
                    (
                        out var a,
                        Adder.CreateDefaultParameters
                        (
                            precedingCarryOver,
                            i
                        ),
                        new Adder.KeyedInterneuronTagger
                        (
                            precedingVariableInfo != null ?
                                precedingVariableInfo.Inputs.First() :
                                string.Empty
                        ), 
                        parameterExpression: nameof(Adder) + (i + 1)
                    )
                )
                {
                    net.AddReplaceItems(a);
                    precedingCarryOver = a.Parameters.Outputs.CarryOver;
                    precedingVariableInfo = a.VariableInfo;
                }
            }
            return net;
        }

        internal static ReadOnlyNetwork CreateDynamicAdder()
        {
            Network net = new();
            
            if 
            (
                BinaryNeuronParameter.TryCreate(out var precedingCarryOver, nameof(Adder) + 1) &&
                Adder.TryCreate
                (
                    out var a, 
                    Adder.CreateDefaultParameters
                    (
                        precedingCarryOver,
                        0
                    ),
                    new(),
                    parameterExpression: nameof(Adder) + 1
                )
            )
            {
                net.AddReplaceItems(a);
            }

            return net;
        }

        private static ReadOnlyNetwork CreateSubtractors(int count)
        {
            Network net = new();
            BinaryNeuronParameter? precedingBorrow = null;
            VariableInfo? precedingVariableInfo = null;
            for (int i = 0; i < count; i++)
            {
                if 
                (
                    Subtractor.TryCreate
                    (
                        out var s, 
                        Subtractor.CreateDefaultParameters
                        (
                            precedingBorrow, 
                            i
                        ),
                        new 
                        (
                            precedingVariableInfo != null ?
                                precedingVariableInfo.Inputs.First() :
                                string.Empty
                        ),
                        parameterExpression: nameof(Subtractor) + (i + 1)
                    )
                )
                {
                    net.AddReplaceItems(s);
                    precedingBorrow = s.Parameters.Outputs.Borrow;
                    precedingVariableInfo = s.VariableInfo;
                }
            }
            return net;
        }

        private static ReadOnlyNetwork CreateMultiplier()
        {
            Network net = new();

            if
            (
                Multiplier.TryCreate
                (
                    out var a,
                    Multiplier.CreateDefaultParameters(),
                    new(),
                    parameterExpression: nameof(Multiplier) + 1
                )
            )
            {
                net.AddReplaceItems(a);
            }

            return net;
        }

        internal static ReadOnlyNetwork CreateDynamicMultiplier()
        {
            Network net = new();

            if
            (
                BinaryNeuronParameter.TryCreate(out var precedingCarryOver, nameof(Adder) + 1) &&
                Adder.TryCreate
                (
                    out var a,
                    Adder.CreateDefaultParameters
                    (
                        precedingCarryOver,
                        0
                    ),
                    new(),
                    parameterExpression: nameof(Adder) + 1
                ) &&
                Multiplier.TryCreate
                (
                    out var m,
                    Multiplier.CreateDefaultParameters(),
                    new(),
                    parameterExpression: nameof(Multiplier) + 1
                ) &&
                DynamicMultiplier.TryCreate
                (
                    out var dm,
                    m,
                    a,
                    nameof(DynamicMultiplier) + 1
                )
            )
            {
                net.AddReplaceItems(dm);
            }

            return net;
        }
    }
}
