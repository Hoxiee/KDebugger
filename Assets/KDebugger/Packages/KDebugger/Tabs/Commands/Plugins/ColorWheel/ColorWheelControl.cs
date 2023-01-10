// Copyright (c) 2015, Felix Kate All rights reserved.
// Usage of this code is governed by a BSD-style license that can be found in the LICENSE file.

/*<Description>
For the new Unity GUI System won't work on older Unity Versions.
Short script for handling the controls of the color picker GUI element.
The user can drag the slider on the ring to change the hue and the slider in the box to set the blackness and saturation.
If used without prefab add this to an image canvas element which useses the ColorWheelMaterial.
Also needs 2 subobjects with images as slider graphics and an even trigger for clicking that references the OnClick() method of this script.
*/

using UnityEngine;
using UnityEngine.UI;

public class ColorWheelControl : MonoBehaviour
{
	[SerializeField] private RectTransform SelectorOut;
	[SerializeField] private RectTransform SelectorIn;

	//Output Color
	public Color Selection;

	//Control values
	private float _outer;
	private Vector2 _inner;

	private bool _dragOuter, _dragInner;

	//The Components of the wheel
	private Material _material;
	private RectTransform _rectTransform;

	private float _halfSize;

	//Set up the transforms
	private void Start()
	{
		//Get the rect transform and make x and y the same to avoid streching
		_rectTransform = (RectTransform)transform;
		_rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, _rectTransform.sizeDelta.x);

		SelectorOut.sizeDelta = _rectTransform.sizeDelta / 20.0f;
		SelectorIn.sizeDelta = _rectTransform.sizeDelta / 20.0f;

		//Calculate the half size
		_halfSize = _rectTransform.sizeDelta.x / 2;

		//Set the material
		_material = GetComponent<Image>().material;

		//Set first selected value to red (0° rotation and upper right corner in the box)
		Selection = Color.red;

		//Update the material of the box to red
		UpdateMaterial();
	}

	//Update the selectors
	private void Update()
	{
		//Drag selector of outer circle
		if (_dragOuter)
		{
			//Get mouse direction
			Vector2 dir = _rectTransform.position - Input.mousePosition;
			dir.Normalize();

			//Calculate the radians
			_outer = Mathf.Atan2(-dir.x, -dir.y);

			//And update
			UpdateMaterial();
			UpdateColor();

			//On mouse release also release the drag
			if (Input.GetMouseButtonUp(0)) _dragOuter = false;

			//Drag selector of inner box
		}
		else if (_dragInner)
		{
			//Get position inside the box
			Vector2 dir = _rectTransform.position - Input.mousePosition;
			dir.x = Mathf.Clamp(dir.x, -_halfSize / 2, _halfSize / 2) + _halfSize / 2;
			dir.y = Mathf.Clamp(dir.y, -_halfSize / 2, _halfSize / 2) + _halfSize / 2;

			//Scale the value to 0 - 1;
			_inner = dir / _halfSize;

			UpdateColor();

			//On mouse release also releaste the drag
			if (Input.GetMouseButtonUp(0)) _dragInner = false;
		}

		//Set the selectors positions
		SelectorOut.localPosition = new Vector3(Mathf.Sin(_outer) * _halfSize * 0.85f, Mathf.Cos(_outer) * _halfSize * 0.85f, 1);
		SelectorIn.localPosition = new Vector3(_halfSize * 0.5f - _inner.x * _halfSize, _halfSize * 0.5f - _inner.y * _halfSize, 1);
	}

	//Update the material of the inner box to match the hue color
	private void UpdateMaterial()
	{
		Color c = Color.white;

		//Calculation of rgb from degree with a modified 3 wave function
		//Check out http://en.wikipedia.org/wiki/File:HSV-RGB-comparison.svg to understand how it should look
		c.r = Mathf.Clamp(2 / Mathf.PI * Mathf.Asin(Mathf.Cos(_outer)) * 1.5f + 0.5f, 0, 1);
		c.g = Mathf.Clamp(2 / Mathf.PI * Mathf.Asin(Mathf.Cos(2 * Mathf.PI * (1.0f / 3.0f) - _outer)) * 1.5f + 0.5f, 0, 1);
		c.b = Mathf.Clamp(2 / Mathf.PI * Mathf.Asin(Mathf.Cos(2 * Mathf.PI * (2.0f / 3.0f) - _outer)) * 1.5f + 0.5f, 0, 1);

		_material.SetColor("_Color", c);
	}

	//Gets called after changes
	private void UpdateColor()
	{
		Color c = Color.white;

		//Calculation of color same as above
		c.r = Mathf.Clamp(2 / Mathf.PI * Mathf.Asin(Mathf.Cos(_outer)) * 1.5f + 0.5f, 0, 1);
		c.g = Mathf.Clamp(2 / Mathf.PI * Mathf.Asin(Mathf.Cos(2 * Mathf.PI * (1.0f / 3.0f) - _outer)) * 1.5f + 0.5f, 0, 1);
		c.b = Mathf.Clamp(2 / Mathf.PI * Mathf.Asin(Mathf.Cos(2 * Mathf.PI * (2.0f / 3.0f) - _outer)) * 1.5f + 0.5f, 0, 1);

		//Add the colors of the inner box
		c = Color.Lerp(c, Color.white, _inner.x);
		c = Color.Lerp(c, Color.black, _inner.y);

		Selection = c;
	}
	
	//Method for setting the picker to a given color
	public void PickColor(Color c)
	{
		//Get hsb color from the rgb values
		float max = Mathf.Max(c.r, c.g, c.b);
		float min = Mathf.Min(c.r, c.g, c.b);

		float hue = 0;
		float sat = (1 - min);

		if (max == min)
		{
			sat = 0;
		}

		hue = Mathf.Atan2(Mathf.Sqrt(3) * (c.g - c.b), 2 * c.r - c.g - c.b);

		//Set the sliders
		_outer = hue;
		_inner.x = 1 - sat;
		_inner.y = 1 - max;

		//And update them once
		UpdateMaterial();
	}
	
	//Gets called by an event trigger at a click
	public void OnClick()
	{
		//Check if click was in outer circle
		if (Vector2.Distance(_rectTransform.position, Input.mousePosition) <= _halfSize &&
		    Vector2.Distance(_rectTransform.position, Input.mousePosition) >= _halfSize - _halfSize / 4)
		{
			_dragOuter = true;
			return;
			//Check if click was in inner box
		}
		else if (Mathf.Abs(_rectTransform.position.x - Input.mousePosition.x) <= _halfSize / 2 &&
		         Mathf.Abs(_rectTransform.position.y - Input.mousePosition.y) <= _halfSize / 2)
		{
			_dragInner = true;
			return;
		}
	}
}