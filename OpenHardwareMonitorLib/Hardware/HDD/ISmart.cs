/*
 
  This Source Code Form is subject to the terms of the Mozilla Public
  License, v. 2.0. If a copy of the MPL was not distributed with this
  file, You can obtain one at http://mozilla.org/MPL/2.0/.
 
  Copyright (C) 2011-2012 Michael Möller <mmoeller@openhardwaremonitor.org>
	
*/

using System;
using System.Collections.Generic;

namespace OpenHardwareMonitor.Hardware.HDD {

  internal interface ISmart : IDisposable {
    bool IsValid { get; }

    /// <summary>
    /// Identifiers of the SMART attributes of the drive, set when it's opened.
    /// The sensors are created from them, not from another read that may fail.
    /// </summary>
    IReadOnlyCollection<byte> AttributeIdentifiers { get; set; }

    void Close();

    bool EnableSmart();

    DriveAttributeValue[] ReadSmartData();

    DriveThresholdValue[] ReadSmartThresholds();

    DrivePerformanceValues ReadThroughputValues();

    bool ReadNameAndFirmwareRevision(out string name, out string firmwareRevision);
  }
}
