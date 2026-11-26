package com.pickgliss.ui
{
   import com.pickgliss.utils.ClassUtils;
   import com.pickgliss.utils.ObjectUtils;
   import com.pickgliss.utils.StringUtils;
   import flash.display.Bitmap;
   import flash.display.BitmapData;
   import flash.display.Sprite;
   import flash.system.ApplicationDomain;
   import flash.utils.Dictionary;
   
   public final class ComponentFactory
   {
      
      private static var _instance:com.pickgliss.ui.ComponentFactory;
      
      private static var COMPONENT_COUNTER:int = 1;
       
      
      private var _allComponents:Dictionary;
      
      private var _model:com.pickgliss.ui.ComponentModel;
      
      public function ComponentFactory(param1:ComponentFactoryEnforcer)
      {
         super();
         this._model = new com.pickgliss.ui.ComponentModel();
         this._allComponents = new Dictionary();
         ClassUtils.uiSourceDomain = ApplicationDomain.currentDomain;
      }
      
      public static function get Instance() : com.pickgliss.ui.ComponentFactory
      {
         if(_instance == null)
         {
            _instance = new com.pickgliss.ui.ComponentFactory(new ComponentFactoryEnforcer());
         }
         return _instance;
      }
      
      public static function parasArgs(param1:String) : Array
      {
         var _loc2_:Array = param1.split(",");
         var _loc3_:int = 0;
         while(_loc3_ < _loc2_.length)
         {
            StringUtils.trim(_loc2_[_loc3_]);
            _loc3_++;
         }
         return _loc2_;
      }
      
      public function creatNumberSprite(param1:int, param2:String, param3:int = 0) : Sprite
      {
         var _loc4_:int = 0;
         var _loc5_:* = null;
         var _loc6_:Sprite = new Sprite();
         var _loc7_:String = String(param1);
         _loc4_ = 0;
         while(_loc4_ < _loc7_.length)
         {
            _loc5_ = this.creatBitmap(param2 + _loc7_.substr(_loc4_,1));
            _loc6_.addChild(_loc5_);
            _loc5_.x = (_loc5_.width + param3) * _loc4_;
            _loc4_++;
         }
         return _loc6_;
      }
      
      public function creat(param1:String, param2:Array = null) : *
      {
         var _loc3_:* = undefined;
          if(Boolean(this._model.getComonentStyle(param1)))
          {
             _loc3_ = this.creatComponentByStylename(param1,param2);
         }
         else if(Boolean(this._model.getBitmapSet(param1)) || ClassUtils.classIsBitmapData(param1))
         {
            _loc3_ = this.creatBitmap(param1);
         }
         else if(Boolean(this._model.getCustomObjectStyle(param1)))
         {
            _loc3_ = this.creatCustomObject(param1,param2);
         }
         else
         {
            _loc3_ = ClassUtils.CreatInstance(param1,param2);
         }
         return _loc3_;
      }
      
      public function creatBitmap(param1:String) : Bitmap
      {
         var _loc2_:BitmapData = null;
         var _loc3_:Bitmap = null;
         var _loc4_:XML = this._model.getBitmapSet(param1);
         if(_loc4_ == null)
         {
            if(!ClassUtils.uiSourceDomain.hasDefinition(param1))
            {
               throw new Error("Bitmap:" + param1 + " is Not Found!",888);
            }
            _loc2_ = ClassUtils.CreatInstance(param1,[0,0]);
            _loc3_ = new Bitmap(_loc2_);
            this._model.addBitmapSet(param1,new XML("<bitmapData resourceLink=\'" + param1 + "\' width=\'" + _loc3_.width + "\' height=\'" + _loc3_.height + "\' />"));
         }
         else
         {
            if(_loc4_.name() == ComponentSetting.BITMAPDATA_TAG_NAME)
            {
               _loc2_ = this.creatBitmapData(param1);
               _loc3_ = new Bitmap(_loc2_,"auto",String(_loc4_.@smoothing) == "true");
            }
            else
            {
               _loc3_ = ClassUtils.CreatInstance(param1);
            }
            ObjectUtils.copyPorpertiesByXML(_loc3_,_loc4_);
         }
         return _loc3_;
      }
      
      public function creatBitmapData(param1:String) : BitmapData
      {
         var _loc2_:BitmapData = null;
         var _loc3_:XML = this._model.getBitmapSet(param1);
         if(_loc3_ == null)
         {
            return ClassUtils.CreatInstance(param1,[0,0]);
         }
         if(_loc3_.name() == ComponentSetting.BITMAPDATA_TAG_NAME)
         {
            _loc2_ = ClassUtils.CreatInstance(param1,[int(_loc3_.@width),int(_loc3_.@height)]);
         }
         else
         {
            _loc2_ = ClassUtils.CreatInstance(param1)["btimapData"];
         }
         return _loc2_;
      }
      
       public function creatComponentByStylename(param1:String, param2:Array = null) : *
       {
          var _loc3_:XML = this.getComponentStyle(param1);
          var _loc4_:String = _loc3_.@classname;
           if(!this.validateComponentStyle(param1,_loc3_))
           {
              trace("[BAG][ERROR] style=" + param1 + " rejected before instantiation");
              throw new Error("Invalid component style: " + param1);
           }
           var _loc6_:XML = this._model.getComonentStyle(param1);
           var _loc7_:String = _loc6_ == null ? "" : String(_loc6_.@parentStyle);
           var _loc8_:String = "";
           var _loc9_:String = "";
           var _loc10_:String = "";
           var _loc11_:String = String(_loc3_.@componentModule);
           var _loc12_:String = "";
           try
           {
              _loc8_ = _loc3_.toXMLString().replace(/\r/g," ").replace(/\n/g," ");
           }
           catch(e:Error)
           {
              _loc8_ = "<unavailable>";
           }
           try
           {
              if(_loc11_ != "")
              {
                 _loc12_ = ComponentSetting.getUISourcePath(_loc11_);
                 if(_loc12_ != null && _loc12_ != "")
                 {
                    _loc10_ = ComponentSetting.FLASHSITE + _loc12_;
                 }
              }
           }
           catch(e:Error)
           {
              _loc10_ = "";
           }
           if(_loc3_.@resource.length() > 0)
           {
              _loc9_ = " resource=" + String(_loc3_.@resource);
           }
           else if(_loc3_.@source.length() > 0)
           {
              _loc9_ = " source=" + String(_loc3_.@source);
           }
           else if(_loc3_.@swf.length() > 0)
           {
              _loc9_ = " swf=" + String(_loc3_.@swf);
           }
           if(_loc10_ != "")
           {
              _loc9_ = _loc9_ + " moduleResource=" + _loc10_;
           }
           trace("[BAG][STYLE] style=" + param1 + " parentStyle=" + _loc7_ + " resolvedXML=" + _loc8_ + " classname=" + _loc4_ + " componentModule=" + _loc11_ + _loc9_);
            var _loc5_:* = ClassUtils.CreatInstance(_loc4_,param2);
          if(_loc5_ == null)
          {
             trace("[BAG][ERROR] style=" + param1 + " produced empty component");
             throw new Error("Empty component: " + param1);
          }
          _loc5_.id = this.componentID;
         this._allComponents[_loc5_.id] = _loc5_;
         if(ClassUtils.classIsComponent(_loc4_))
         {
            _loc5_.beginChanges();
            ObjectUtils.copyPorpertiesByXML(_loc5_,_loc3_);
            _loc5_.commitChanges();
         }
         else
         {
            ObjectUtils.copyPorpertiesByXML(_loc5_,_loc3_);
         }
         _loc5_["stylename"] = param1;
         return _loc5_;
      }
      
        private function getComponentStyle(param1:String) : XML
        {
          var _loc2_:XML = null;
           var _loc3_:XML = this._model.getComonentStyle(param1);
           if(_loc3_ == null)
          {
             throw new Error("Component style not found: " + param1);
          }
           _loc3_ = new XML(_loc3_.toXMLString());
           var _loc4_:Dictionary = new Dictionary();
            while(_loc3_.@parentStyle.length() > 0)
           {
              var _loc5_:String = String(_loc3_.@parentStyle);
              if(_loc4_[_loc5_])
              {
                 throw new Error("Parent component style cycle: " + param1);
              }
              _loc4_[_loc5_] = true;
              _loc2_ = this._model.getComonentStyle(_loc5_);
              if(_loc2_ == null)
              {
                 throw new Error("Parent component style not found: " + _loc5_ + " (requested: " + param1 + ")");
              }
              _loc2_ = new XML(_loc2_.toXMLString());
              delete _loc3_.@parentStyle;
              ObjectUtils.combineXML(_loc3_,_loc2_);
          }
           return _loc3_;
        }

        public function validateComponentStyle(param1:String, param2:XML = null) : Boolean
        {
           var _loc3_:XML = param2;
           try
           {
              if(_loc3_ == null)
              {
                 _loc3_ = this.getComponentStyle(param1);
              }
              if(_loc3_ == null || String(_loc3_.@stylename) == "" || String(_loc3_.@classname) == "")
              {
                 return false;
              }
              if(String(_loc3_.@componentModule) == "")
              {
                 trace("[BAG][ERROR] style=" + param1 + " missing componentModule");
                 return false;
              }
              if(!ClassUtils.hasDefinition(String(_loc3_.@classname)))
              {
                 trace("[BAG][LOAD] style=" + param1 + " waiting classname=" + String(_loc3_.@classname));
                 return false;
              }
              return true;
           }
           catch(e:Error)
           {
              trace("[BAG][ERROR] style=" + param1 + " validation=" + e.message);
              return false;
           }
            return false;
         }

       public function hasComponentStyle(param1:String) : Boolean
       {
          return this._model.getComonentStyle(param1) != null;
       }
       
       public function getCustomStyle(param1:String) : XML
      {
         var _loc2_:XML = null;
         var _loc3_:XML = this._model.getCustomObjectStyle(param1);
         if(_loc3_ == null)
         {
            return null;
         }
         while(Boolean(_loc3_) && _loc3_.hasOwnProperty("@parentStyle"))
         {
            _loc2_ = this._model.getCustomObjectStyle(String(_loc3_.@parentStyle));
            delete _loc3_.@parentStyle;
            ObjectUtils.combineXML(_loc3_,_loc2_);
         }
         return _loc3_;
      }
      
      public function creatCustomObject(param1:String, param2:Array = null) : *
      {
         var _loc3_:XML = this.getCustomStyle(param1);
         var _loc4_:String = _loc3_.@classname;
         var _loc5_:* = ClassUtils.CreatInstance(_loc4_,param2);
         ObjectUtils.copyPorpertiesByXML(_loc5_,_loc3_);
         return _loc5_;
      }
      
      public function getComponentByID(param1:int) : *
      {
         return this._allComponents[param1];
      }
      
      public function checkAllComponentDispose(param1:Array) : void
      {
         var _loc2_:XML = null;
         var _loc3_:* = undefined;
         var _loc4_:Dictionary = this._model.allComponentStyle;
         var _loc5_:int = int(param1.length);
         var _loc6_:int = 1;
         var _loc7_:int = 0;
         while(_loc7_ < param1.length)
         {
            for each(_loc2_ in _loc4_)
            {
               if(_loc2_.@componentModule != null && _loc2_.@componentModule == param1[_loc7_])
               {
                  for each(_loc3_ in this._allComponents)
                  {
                     if(_loc3_ && _loc3_.stylename == _loc2_.@stylename)
                     {
                        _loc6_++;
                     }
                  }
               }
            }
            _loc7_++;
         }
      }
      
      public function removeComponent(param1:int) : void
      {
         delete this._allComponents[param1];
      }
      
      public function creatFrameFilters(param1:String) : Array
      {
         var _loc2_:Array = parasArgs(param1);
         var _loc3_:Array = [];
         var _loc4_:int = 0;
         while(_loc4_ < _loc2_.length)
         {
            if(_loc2_[_loc4_] == "null")
            {
               _loc3_.push(null);
            }
            else
            {
               _loc3_.push(this.creatFilters(_loc2_[_loc4_]));
            }
            _loc4_++;
         }
         return _loc3_;
      }
      
      public function creatFilters(param1:String) : Array
      {
         var _loc2_:Array = param1.split("|");
         var _loc3_:Array = [];
         var _loc4_:int = 0;
         while(_loc4_ < _loc2_.length)
         {
            _loc3_.push(ComponentFactory.Instance.model.getSet(_loc2_[_loc4_]));
            _loc4_++;
         }
         return _loc3_;
      }
      
      public function get model() : com.pickgliss.ui.ComponentModel
      {
         return this._model;
      }
      
      public function setup(param1:XML) : void
      {
         this._model.addComponentSet(param1);
      }
      
      public function get componentID() : int
      {
         return COMPONENT_COUNTER++;
      }
   }
}

class ComponentFactoryEnforcer
{
    
   
   public function ComponentFactoryEnforcer()
   {
      super();
   }
}
