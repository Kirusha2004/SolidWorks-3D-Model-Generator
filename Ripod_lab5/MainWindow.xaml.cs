using System;
using System.Runtime.InteropServices;
using System.Windows;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace lab5
{
    public partial class MainWindow : Window
    {
        private ISldWorks sld;
        private ModelDoc2 modelDoc;
        private SketchManager sketchManager;

        // Dimensions for Step 1 (Base)
        public double x1 = 0.094; // 94 mm width
        public double y1 = 0.160; // 160 mm length
        public double z1 = 0.022; // 22 mm height

        // Dimensions for Step 2 (Top)
        public double x2 = 0.065; // 65 mm width
        public double y2 = 0.160; // 160 mm length
        public double z2 = 0.076; // 76 mm height

        // Dimensions for Step 3 (Rectangle for Cut)
        public double x3 = 0.024; // 24 mm length (x-direction)
        public double y3 = 0.016; // 16 mm width (y-direction)

        // Dimensions for Step 4 (Side Rectangular Cut)
        public double width5 = 0.066; // 66 mm width
        public double height5 = 0.010; // 10 mm height

        // Dimensions for Step 5 (Semi-Circle Cut)
        public double radius6 = 0.035; // 35 mm radius

        private SketchPoint first, second;
        private Feature body1, body2, sketchFeature, cutFeature;
        private int currentStep = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BuildAllButton_Click(object sender, RoutedEventArgs e)
        {
            InitializeSolidWorks();
            if (sld == null) return;

            body1 = Step1();
            body2 = Step2();
            sketchFeature = Step3();
            cutFeature = Step4();
            sketchFeature = Step5();
            cutFeature = Step6(); // Added Step 6 to include semi-circle cut
            currentStep = 5;
        }

        private void BuildStepButton_Click(object sender, RoutedEventArgs e)
        {
            StepExec();
        }

        private void BuildCustomStepButton_Click(object sender, RoutedEventArgs e)
        {
            StepWindow stepWindow = new StepWindow(this, currentStep);
            stepWindow.ShowDialog();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearDocument();
        }

        private void InitializeSolidWorks()
        {
            try
            {
                sld = (ISldWorks)Marshal.GetActiveObject("SldWorks.Application");
            }
            catch
            {
                MessageBox.Show("Failed to connect to SolidWorks");
                return;
            }

            if (sld.IActiveDoc == null)
            {
                sld.NewPart();
            }

            modelDoc = sld.IActiveDoc2;
            sketchManager = (SketchManager)modelDoc.SketchManager;
        }

        private Feature Step1()
        {
            modelDoc.Extension.SelectByID2("Top Plane", "PLANE", 0, 0, 0, false, 0, null, 0);
            sketchManager.InsertSketch(true);

            sketchManager.CreateCenterRectangle(0, 0, 0, x1 / 2, y1 / 2, 0);

            first = sketchManager.CreatePoint(-x1 / 2, 0, 0);
            second = sketchManager.CreatePoint(x1 / 2, 0, 0);
            first.Select(true);
            second.Select(true);
            modelDoc.IAddHorizontalDimension2(0, 0, 0.06);
            modelDoc.ClearSelection();

            first = sketchManager.CreatePoint(-x1 / 2, -y1 / 2, 0);
            second = sketchManager.CreatePoint(-x1 / 2, y1 / 2, 0);
            first.Select(true);
            second.Select(true);
            modelDoc.IAddVerticalDimension2(-x1 / 2 - 0.01, 0, 0);
            modelDoc.ClearSelection();

            sketchManager.CreateCenterLine(-x1 / 2, 0, 0, x1 / 2, 0, 0);
            sketchManager.CreateCenterLine(0, -y1 / 2, 0, 0, y1 / 2, 0);

            return modelDoc.FeatureManager.FeatureExtrusion2(true, false, false, 0, 0, z1, 0.01, false, false, false, false, 0, 0,
                false, false, false, false, true, true, true, 0, 0, false);
        }

        private Feature Step2()
        {
            var faces = (object[])body1.GetFaces();
            var topFace = (Face2)faces[0];
            ((Entity)topFace).Select2(false, 0);
            sketchManager.InsertSketch(true);

            sketchManager.CreateCenterRectangle(0, 0, 0, x2 / 2, y2 / 2, 0);

            first = sketchManager.CreatePoint(-x2 / 2, 0, 0);
            second = sketchManager.CreatePoint(x2 / 2, 0, 0);
            first.Select(true);
            second.Select(true);
            modelDoc.IAddHorizontalDimension2(0, 0, 0.06);
            modelDoc.ClearSelection();

            first = sketchManager.CreatePoint(-x2 / 2, -y2 / 2, 0);
            second = sketchManager.CreatePoint(-x2 / 2, y2 / 2, 0);
            first.Select(true);
            second.Select(true);
            modelDoc.IAddVerticalDimension2(-x2 / 2 - 0.01, 0, 0);
            modelDoc.ClearSelection();

            return modelDoc.FeatureManager.FeatureExtrusion2(true, false, true, 0, 0, z2, 0.01, false, false, false, false, 0, 0,
                false, false, false, false, true, true, true, 0, 0, false);
        }

        private Feature Step3()
        {
            var faces = (object[])body2.GetFaces();
            var topFace = (Face2)faces[0];
            ((Entity)topFace).Select2(false, 0);
            sketchManager.InsertSketch(true);

            void DrawRect(double yCenter)
            {
                double xLeft = -x3 / 2;
                double xRight = x3 / 2;
                double yBot = yCenter - y3 / 2;
                double yTop = yCenter + y3 / 2;

                sketchManager.CreateLine(xLeft, yBot, 0, xRight, yBot, 0);
                sketchManager.CreateLine(xRight, yBot, 0, xRight, yTop, 0);
                sketchManager.CreateLine(xRight, yTop, 0, xLeft, yTop, 0);
                sketchManager.CreateLine(xLeft, yTop, 0, xLeft, yBot, 0);
            }

            DrawRect(-0.072);
            DrawRect(+0.072);

            sketchManager.InsertSketch(true);
            return (Feature)modelDoc.GetActiveSketch2();
        }

        private Feature Step4()
        {
            return modelDoc.FeatureManager.FeatureCut3(
                true, false, false,
                (int)swEndConditions_e.swEndCondThroughAll,
                (int)swEndConditions_e.swEndCondThroughAll,
                0, 0,
                false, false, false, false,
                0, 0,
                false, false, false, false,
                false, true, true, true, true,
                false, 0, 0, false
            );
        }

        private Feature Step5()
        {
            modelDoc.Extension.SelectByID2("Front Plane", "PLANE", 0, 0, 0, false, 0, null, 0);
            var refPlane = modelDoc.FeatureManager.InsertRefPlane(
                (int)swRefPlaneReferenceConstraints_e.swRefPlaneReferenceConstraint_Distance,
                0.300,
                0, 0,
                0, 0);

            ((Entity)refPlane).Select2(false, 0);
            sketchManager.InsertSketch(true);

            double halfWidth = width5 / 2;
            double yBot = 0;
            double yTop = yBot + height5;

            sketchManager.CreateLine(-halfWidth, yBot, 0, halfWidth, yBot, 0);
            sketchManager.CreateLine(halfWidth, yBot, 0, halfWidth, yTop, 0);
            sketchManager.CreateLine(halfWidth, yTop, 0, -halfWidth, yTop, 0);
            sketchManager.CreateLine(-halfWidth, yTop, 0, -halfWidth, yBot, 0);

            sketchManager.InsertSketch(true);

            return modelDoc.FeatureManager.FeatureCut3(
                true,
                false,
                false,
                (int)swEndConditions_e.swEndCondThroughAll,
                (int)swEndConditions_e.swEndCondThroughAll,
                0, 0,
                false, false, false, false,
                0, 0,
                false, false, false, false,
                false, true, true, true, true,
                false, 0, 0, false
            );
        }

        private Feature Step6()
        {
            modelDoc.Extension.SelectByID2("Right Plane", "PLANE", 0, 0, 0, false, 0, null, 0);
            var refPlane = modelDoc.FeatureManager.InsertRefPlane(
                (int)swRefPlaneReferenceConstraints_e.swRefPlaneReferenceConstraint_Distance,
                0.247,
                0, 0,
                0, 0);

            ((Entity)refPlane).Select2(false, 0);
            sketchManager.InsertSketch(true);

            double centerY = z2;
            double centerZ = 0.098 - radius6; // Top edge at 98 mm
            double radius = radius6;

            sketchManager.CreateArc(
                0, centerY, centerZ,
                radius, centerY, centerZ,
                -radius, centerY, centerZ,
                -1);

            sketchManager.CreateLine(
                -radius, centerY, centerZ,
                radius, centerY, centerZ);

            sketchManager.InsertSketch(true);

            return modelDoc.FeatureManager.FeatureCut3(
                true,
                false,
                false,
                (int)swEndConditions_e.swEndCondThroughAll,
                (int)swEndConditions_e.swEndCondThroughAll,
                0, 0,
                false, false, false, false,
                0, 0,
                false, false, false, false,
                false, true, true, true, true,
                false, 0, 0, false
            );
        }

        public void StepExec(double? customX = null, double? customY = null, double? customZ = null)
        {
            InitializeSolidWorks();
            if (sld == null) return;

            switch (currentStep)
            {
                case 0:
                    if (customX.HasValue && customY.HasValue && customZ.HasValue)
                    {
                        x1 = customX.Value;
                        y1 = customY.Value;
                        z1 = customZ.Value;
                    }
                    body1 = Step1();
                    currentStep++;
                    break;
                case 1:
                    if (customX.HasValue && customY.HasValue && customZ.HasValue)
                    {
                        x2 = customX.Value;
                        y2 = customY.Value;
                        z2 = customZ.Value;
                    }
                    body2 = Step2();
                    currentStep++;
                    break;
                case 2:
                    if (customX.HasValue && customY.HasValue)
                    {
                        x3 = customX.Value;
                        y3 = customY.Value;
                    }
                    sketchFeature = Step3();
                    cutFeature = Step4();
                    currentStep++;
                    break;
                case 3:
                    if (customX.HasValue && customY.HasValue)
                    {
                        width5 = customX.Value;
                        height5 = customY.Value;
                    }
                    sketchFeature = Step5();
                    currentStep++;
                    break;
                case 4:
                    if (customX.HasValue)
                    {
                        radius6 = customX.Value;
                    }
                    sketchFeature = Step6();
                    currentStep++;
                    break;
                default:
                    currentStep = 0;
                    ClearDocument();
                    break;
            }
        }

        private void ClearDocument()
        {
            if (modelDoc == null) return;

            Feature feat = modelDoc.FirstFeature();
            while (feat != null)
            {
                Feature nextFeat = feat.GetNextFeature();
                feat.Select(true);
                modelDoc.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed);
                feat = nextFeat;
            }

            currentStep = 0;
            body1 = null;
            body2 = null;
            sketchFeature = null;
            cutFeature = null;
        }
    }
}