using LiteGL.CommonSet;
using LiteGL.Frames;
using LiteGL.Handlers;
using LiteGL.Model;
using LiteGL.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;

namespace LiteGL.mdi
{
    [ContentProperty("Content")]
    public class MdiChild : Control, IObserverLg<MessageInfo>
    {
        public Profile Profile { get; set; }

        #region Constants

        /// <summary>
        /// Width of minimized window.
        /// </summary>
        internal const int MinimizedWidth = 160;

        /// <summary>
        /// Height of minimized window.
        /// </summary>
        internal const int MinimizedHeight = 29;

        #endregion

        #region Dependency Properties

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.ContentProperty dependency property.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.ContentProperty property.</returns>
        public static readonly DependencyProperty ContentProperty =
            DependencyProperty.Register("Content", typeof(UIElement), typeof(MdiChild));

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.TitleProperty dependency property.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.TitleProperty property.</returns>
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(MdiChild));

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.ResizableProperty dependency property.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.ResizableProperty property.</returns>
        public static readonly DependencyProperty ResizableProperty =
            DependencyProperty.Register("Resizable", typeof(bool), typeof(MdiChild),
            new UIPropertyMetadata(true));

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.FocusedProperty dependency property.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.FocusedProperty property.</returns>
        public static readonly DependencyProperty FocusedProperty =
            DependencyProperty.Register("Focused", typeof(bool), typeof(MdiChild),
            new UIPropertyMetadata(false, new PropertyChangedCallback(FocusedValueChanged)));

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.PositionProperty dependency property.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.PositionProperty property.</returns>
        public static readonly DependencyProperty PositionProperty =
            DependencyProperty.Register("Position", typeof(Point), typeof(MdiChild),
            new UIPropertyMetadata(new Point(0, 0), new PropertyChangedCallback(PositionValueChanged)));

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.ButtonsProperty dependency property.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.ButtonsProperty property.</returns>
        public static readonly DependencyProperty ButtonsProperty =
            DependencyProperty.Register("Buttons", typeof(Panel), typeof(MdiChild),
            new UIPropertyMetadata(null));


        #endregion

        #region Depedency Events

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.ClosingEvent routed event.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.ClosingEvent routed event.</returns>
        public static readonly RoutedEvent ClosingEvent =
            EventManager.RegisterRoutedEvent("Closing", RoutingStrategy.Bubble, typeof(ClosingEventArgs), typeof(MdiChild));

        /// <summary>
        /// Identifies the WPF.MDI.MdiChild.ClosedEvent routed event.
        /// </summary>
        /// <returns>The identifier for the WPF.MDI.MdiChild.ClosedEvent routed event.</returns>
        public static readonly RoutedEvent ClosedEvent =
            EventManager.RegisterRoutedEvent("Closed", RoutingStrategy.Bubble, typeof(RoutedEventArgs), typeof(MdiChild));

        #endregion

        #region Property Accessors

        /// <summary>
        /// Gets or sets the content.
        /// This is a dependency property.
        /// </summary>
        /// <value>The content.</value>
        public UIElement Content
        {
            get { return (UIElement)GetValue(ContentProperty); }
            set { SetValue(ContentProperty, value); }
        }

        /// <summary>
        /// Gets or sets the window title.
        /// This is a dependency property.
        /// </summary>
        /// <value>The window title.</value>
        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the [window is resizable].
        /// This is a dependency property.
        /// </summary>
        /// <value><c>true</c> if [window is resizable]; otherwise, <c>false</c>.</value>
        public bool Resizable
        {
            get { return (bool)GetValue(ResizableProperty); }
            set { SetValue(ResizableProperty, value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the [window is focused].
        /// This is a dependency property.
        /// </summary>
        /// <value><c>true</c> if [window is focused]; otherwise, <c>false</c>.</value>
        public bool Focused
        {
            get { return (bool)GetValue(FocusedProperty); }
            set { SetValue(FocusedProperty, value); }
        }

        /// <summary>
        /// Gets or sets position of top left corner of window.
        /// This is a dependency property.
        /// </summary>
        public Point Position
        {
            get { return (Point)GetValue(PositionProperty); }
            set { SetValue(PositionProperty, value); }
        }

        /// <summary>
        /// Gets buttons for window in maximized state.
        /// </summary>
        public Panel Buttons
        {
            get { return (Panel)GetValue(ButtonsProperty); }
            private set { SetValue(ButtonsProperty, value); }
        }

        #endregion

        #region Event Accessors

        public event RoutedEventHandler Closing
        {
            add { AddHandler(ClosingEvent, value); }
            remove { RemoveHandler(ClosingEvent, value); }
        }

        public event RoutedEventHandler Closed
        {
            add { AddHandler(ClosedEvent, value); }
            remove { RemoveHandler(ClosedEvent, value); }
        }

        #endregion

        #region Member Declarations

        #region Top Buttons


        private Button closeButton;


        #endregion

        /// <summary>
        /// Gets or sets the container.
        /// </summary>
        /// <value>The container.</value>
        public MdiContainer Container { get; private set; }

        /// <summary>
        /// Position of window in Minimized state.
        /// </summary>
        private Point minimizedPosition = new Point(-1, -1);

        #endregion

        /// <summary>
        /// Initializes the <see cref="MdiChild"/> class.
        /// </summary>
        static MdiChild()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MdiChild), new FrameworkPropertyMetadata(typeof(MdiChild)));
        }

        private readonly IDisposable _Cancellation;

        /// <summary>
        /// Initializes a new instance of the <see cref="MdiChild"/> class.
        /// </summary>
        public MdiChild()
        {
            Focusable = IsTabStop = false;

            Loaded += MdiChild_Loaded;
            GotFocus += MdiChild_GotFocus;
            KeyDown += MdiChild_KeyDown;

            _Cancellation = ProfileHandler.Item.Subscribe(this);
        }

        private static void MdiChild_KeyDown(object sender, KeyEventArgs e)
        {
            MdiChild mdiChild = (MdiChild)sender;
            switch (e.Key)
            {
                case Key.F4:
                    if (e.KeyboardDevice.Modifiers == ModifierKeys.Control)
                    {
                        mdiChild.Close();
                        e.Handled = true;
                    }
                    break;
            }
        }

        #region Control Events

        /// <summary>
        /// Handles the Loaded event of the MdiChild control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.RoutedEventArgs"/> instance containing the event data.</param>
        private void MdiChild_Loaded(object sender, RoutedEventArgs e)
        {
            FrameworkElement currentControl = this;

            while (currentControl != null && currentControl.GetType() != typeof(MdiContainer))
                currentControl = (FrameworkElement)currentControl.Parent;

            if (currentControl != null)
                Container = (MdiContainer)currentControl;
            //else throw new Exception("Unable to find MdiContainer parent.");
        }

        /// <summary>
        /// Handles the GotFocus event of the MdiChild control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.RoutedEventArgs"/> instance containing the event data.</param>
        private void MdiChild_GotFocus(object sender, RoutedEventArgs e)
        {
            Focus();
        }

        #endregion

        #region Control Overrides

        /// <summary>
        /// When overridden in a derived class, is invoked whenever application code or internal processes call <see cref="M:System.Windows.FrameworkElement.ApplyTemplate"/>.
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            closeButton = (Button)Template.FindName("CloseButton", this);

            if (closeButton != null)
                closeButton.Click += new RoutedEventHandler(closeButton_Click);

            Thumb dragThumb = (Thumb)Template.FindName("DragThumb", this);

            if (dragThumb != null)
            {
                dragThumb.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);
                dragThumb.DragDelta += new DragDeltaEventHandler(dragThumb_DragDelta);
            }

            Thumb resizeLeft = (Thumb)Template.FindName("ResizeLeft", this);
            Thumb resizeTopLeft = (Thumb)Template.FindName("ResizeTopLeft", this);
            Thumb resizeTop = (Thumb)Template.FindName("ResizeTop", this);
            Thumb resizeTopRight = (Thumb)Template.FindName("ResizeTopRight", this);
            Thumb resizeRight = (Thumb)Template.FindName("ResizeRight", this);
            Thumb resizeBottomRight = (Thumb)Template.FindName("ResizeBottomRight", this);
            Thumb resizeBottom = (Thumb)Template.FindName("ResizeBottom", this);
            Thumb resizeBottomLeft = (Thumb)Template.FindName("ResizeBottomLeft", this);

            if (resizeLeft != null)
            {
                resizeLeft.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);
                resizeLeft.DragDelta += new DragDeltaEventHandler(ResizeLeft_DragDelta);
            }

            if (resizeTop != null)
            {
                resizeTop.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);
                resizeTop.DragDelta += new DragDeltaEventHandler(ResizeTop_DragDelta);
            }

            if (resizeRight != null)
            {
                resizeRight.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);
                resizeRight.DragDelta += new DragDeltaEventHandler(ResizeRight_DragDelta);
            }

            if (resizeBottom != null)
            {
                resizeBottom.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);
                resizeBottom.DragDelta += new DragDeltaEventHandler(ResizeBottom_DragDelta);
            }

            if (resizeTopLeft != null)
            {
                resizeTopLeft.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);

                resizeTopLeft.DragDelta += (sender, e) =>
                {
                    ResizeTop_DragDelta(null, e);
                    ResizeLeft_DragDelta(null, e);

                    Container.InvalidateSize();
                };
            }

            if (resizeTopRight != null)
            {
                resizeTopRight.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);

                resizeTopRight.DragDelta += (sender, e) =>
                {
                    ResizeTop_DragDelta(null, e);
                    ResizeRight_DragDelta(null, e);

                    Container.InvalidateSize();
                };
            }

            if (resizeBottomRight != null)
            {
                resizeBottomRight.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);

                resizeBottomRight.DragDelta += (sender, e) =>
                {
                    ResizeBottom_DragDelta(null, e);
                    ResizeRight_DragDelta(null, e);

                    Container.InvalidateSize();
                };
            }

            if (resizeBottomLeft != null)
            {
                resizeBottomLeft.DragStarted += new DragStartedEventHandler(Thumb_DragStarted);

                resizeBottomLeft.DragDelta += (sender, e) =>
                {
                    ResizeBottom_DragDelta(null, e);
                    ResizeLeft_DragDelta(null, e);

                    Container.InvalidateSize();
                };
            }
        }

        /// <summary>
        /// Invoked when an unhandled <see cref="E:System.Windows.Input.Mouse.MouseDown"/> attached event reaches an element in its route that is derived from this class. Implement this method to add class handling for this event.
        /// </summary>
        /// <param name="e">The <see cref="T:System.Windows.Input.MouseButtonEventArgs"/> that contains the event data. This event data reports details about the mouse button that was pressed and the handled state.</param>
        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);

            Focused = true;
        }

        #endregion

        #region Top Button Events

        /// <summary>
        /// Handles the Click event of the closeButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.RoutedEventArgs"/> instance containing the event data.</param>
        private void closeButton_Click(object sender, RoutedEventArgs e)
        {
            ClosingEventArgs eventArgs = new ClosingEventArgs(ClosingEvent);
            RaiseEvent(eventArgs);

            if (eventArgs.Cancel)
                return;

            Close();

            RaiseEvent(new RoutedEventArgs(ClosedEvent));
        }

        #endregion

        #region Thumb Events

        /// <summary>
        /// Handles the DragStarted event of the Thumb control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.Primitives.DragStartedEventArgs"/> instance containing the event data.</param>
        private void Thumb_DragStarted(object sender, DragStartedEventArgs e)
        {
            if (!Focused)
                Focused = true;
        }

        /// <summary>
        /// Handles the DragDelta event of the ResizeLeft control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.Primitives.DragDeltaEventArgs"/> instance containing the event data.</param>
        private void ResizeLeft_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (Width - e.HorizontalChange < MinWidth)
                return;

            double newLeft = e.HorizontalChange;

            if (Position.X + newLeft < 0)
                newLeft = 0 - Position.X;

            Width -= newLeft;
            Position = new Point(Position.X + newLeft, Position.Y);

            if (sender != null)
                Container.InvalidateSize();
        }

        /// <summary>
        /// Handles the DragDelta event of the ResizeTop control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.Primitives.DragDeltaEventArgs"/> instance containing the event data.</param>
        private void ResizeTop_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (Height - e.VerticalChange < MinHeight)
                return;

            double newTop = e.VerticalChange;

            if (Position.Y + newTop < 0)
                newTop = 0 - Position.Y;

            Height -= newTop;
            Position = new Point(Position.X, Position.Y + newTop);

            if (sender != null)
                Container.InvalidateSize();
        }

        /// <summary>
        /// Handles the DragDelta event of the ResizeRight control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.Primitives.DragDeltaEventArgs"/> instance containing the event data.</param>
        private void ResizeRight_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (Width + e.HorizontalChange < MinWidth)
                return;

            Width += e.HorizontalChange;

            if (sender != null)
                Container.InvalidateSize();
        }

        /// <summary>
        /// Handles the DragDelta event of the ResizeBottom control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.Primitives.DragDeltaEventArgs"/> instance containing the event data.</param>
        private void ResizeBottom_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (Height + e.VerticalChange < MinHeight)
                return;

            Height += e.VerticalChange;

            if (sender != null)
                Container.InvalidateSize();
        }

        #endregion

        #region Control Drag Event

        /// <summary>
        /// Handles the DragDelta event of the dragThumb control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Controls.Primitives.DragDeltaEventArgs"/> instance containing the event data.</param>
        private void dragThumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            double newLeft = Position.X + e.HorizontalChange,
                newTop = Position.Y + e.VerticalChange;

            if (newLeft < 0)
                newLeft = 0;
            if (newTop < 0)
                newTop = 0;

            Position = new Point(newLeft, newTop);

            Container.InvalidateSize();
        }

        #endregion

        #region Dependency Property Events

        /// <summary>
        /// Dependency property event once the position value has changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private static void PositionValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if ((Point)e.NewValue == (Point)e.OldValue)
                return;

            MdiChild mdiChild = (MdiChild)sender;
            Point newPosition = (Point)e.NewValue;

            Canvas.SetTop(mdiChild, newPosition.Y < 0 ? 0 : newPosition.Y);
            Canvas.SetLeft(mdiChild, newPosition.X < 0 ? 0 : newPosition.X);
        }

        /// <summary>
        /// Dependency property event once the focused value has changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private static void FocusedValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue == (bool)e.OldValue)
                return;

            MdiChild mdiChild = (MdiChild)sender;
            bool focused = (bool)e.NewValue;
            if (focused)
            {
                mdiChild.Dispatcher.BeginInvoke(new Func<IInputElement, IInputElement>(Keyboard.Focus), System.Windows.Threading.DispatcherPriority.ApplicationIdle, mdiChild.Content);
                mdiChild.RaiseEvent(new RoutedEventArgs(GotFocusEvent, mdiChild));
            }
            else
                mdiChild.RaiseEvent(new RoutedEventArgs(LostFocusEvent, mdiChild));
        }

        /// <summary>
        /// Dependency property event once the minimize box value has changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private static void MinimizeBoxValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            MdiChild mdiChild = (MdiChild)sender;
            bool visible = (bool)e.NewValue;
        }

        /// <summary>
        /// Dependency property event once the maximize box value has changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private static void MaximizeBoxValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            MdiChild mdiChild = (MdiChild)sender;
            bool visible = (bool)e.NewValue;

        }

        #endregion

        /// <summary>
        /// Set focus to the child window and brings into view.
        /// </summary>
        public new void Focus()
        {
            MdiContainer.Focus(this);
        }

        /// <summary>
        /// Manually closes the child window.
        /// </summary>
        public void Close()
        {
            if (Buttons != null)
                Buttons.Children.Clear();
            Container.Children.Remove(this);
            _Cancellation.Dispose();

        }

        public void OnNext(MessageInfo value)
        {
            switch (value.MessageType)
            {
                case MessageType.EditProfileFromFile:
                    {
                        if (value.obj is Profile p && p.Id == Profile.Id)
                            Title = Common.Routing.TitleMdiForm(p);
                    }
                    break;
                case MessageType.DeleteProfile:
                    {
                        if (value.obj is Profile p && p.Id == Profile.Id)
                            this.Close();
                    }
                    break;
                default:
                    break;
            }
            if (this.Content is FrameProfile content && content.DataContext is FrameProfileVM dc)
                dc.OnNext(value);
        }

        public void OnError(Exception error)
        {
            //throw new NotImplementedException();
        }

        public void OnCompleted()
        {
            //throw new NotImplementedException();
        }
    }
}