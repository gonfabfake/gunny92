package eliteGame.view
{
   import flash.display.Sprite;
   import flash.events.Event;
   import flash.events.MouseEvent;
   import flash.text.TextField;
   import flash.text.TextFormat;
   import flash.text.TextFormatAlign;
   import com.pickgliss.ui.core.Disposeable;

   // Cinco categorias sem exigir novos assets ou estilos XML.
   public class EliteGameCategoryTabs extends Sprite implements Disposeable
   {
      private var _buttons:Array = [];
      private var _labels:Array = ["Nv. 20-30","Nv. 31-40","Nv. 41-50","Nv. 51-60","Nv. 61-70"];
      private var _selected:int = 0;
      private var _buttonWidth:Number = 80;
      private var _buttonHeight:Number = 24;
      private var _gap:Number = 4;

      public function EliteGameCategoryTabs()
      {
         super();
         for(var i:int = 0; i < 5; i++)
         {
            var button:Sprite = new Sprite();
            var label:TextField = new TextField();
            label.selectable = false;
            label.mouseEnabled = false;
            button.buttonMode = true;
            button.mouseChildren = false;
            button.addChild(label);
            button.addEventListener(MouseEvent.CLICK,this.onClick);
            this._buttons.push(button);
            addChild(button);
         }
         this.redraw();
      }

      public function get selectedIndex() : int { return this._selected; }
      public function set selectedIndex(value:int) : void
      {
         value = Math.max(0,Math.min(4,value));
         if(value == this._selected) return;
         this._selected = value;
         this.redraw();
         dispatchEvent(new Event(Event.CHANGE));
      }

      public function layout(totalWidth:Number,height:Number = 24,gap:Number = 4) : void
      {
         this._gap = Math.max(2,gap);
         this._buttonWidth = Math.max(1,(totalWidth - this._gap * 4) / 5);
         this._buttonHeight = Math.max(18,height);
         this.redraw();
      }

      private function redraw() : void
      {
         for(var i:int = 0; i < this._buttons.length; i++)
         {
            var button:Sprite = this._buttons[i];
            button.x = i * (this._buttonWidth + this._gap);
            button.graphics.clear();
            button.graphics.lineStyle(1,i == this._selected ? 0xFFDF86 : 0x80715B);
            button.graphics.beginFill(i == this._selected ? 0x976124 : 0x40392F);
            button.graphics.drawRoundRect(0,0,this._buttonWidth,this._buttonHeight,6,6);
            button.graphics.endFill();
            var label:TextField = button.getChildAt(0) as TextField;
            var format:TextFormat = new TextFormat("_sans",this._buttonWidth < 72 ? 10 : 12,0xFFFFFF,true);
            format.align = TextFormatAlign.CENTER;
            label.defaultTextFormat = format;
            label.width = this._buttonWidth;
            label.height = this._buttonHeight;
            label.text = this._labels[i];
            label.y = Math.max(0,(this._buttonHeight - label.textHeight - 4) / 2);
         }
      }

      private function onClick(event:MouseEvent) : void
      {
         var index:int = this._buttons.indexOf(event.currentTarget);
         if(index >= 0) this.selectedIndex = index;
      }

      public function dispose() : void
      {
         for each(var button:Sprite in this._buttons)
            button.removeEventListener(MouseEvent.CLICK,this.onClick);
         this._buttons = [];
         while(numChildren > 0) removeChildAt(0);
         if(parent != null) parent.removeChild(this);
      }
   }
}
