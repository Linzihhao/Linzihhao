Module DMC_Declare_Function
#Region "Public Declare Function-64"

    Public Declare Function B_DMC_01_get_cardtype_errorcode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_cardtype_errorcode" (ByRef returncode As Short) As Short
    Public Declare Function B_DMC_01_clear_cardtype_errorcode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_clear_cardtype_errorcode" () As Short
    'Initial
    Public Declare Function B_DMC_01_open Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_open" (ByRef existcard As Short) As Short
    Public Declare Function B_DMC_01_get_CardNo_seq Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_CardNo_seq" (ByVal CardNo_seq As UShort, ByRef CardNo As UShort) As Short
    Public Declare Sub B_DMC_01_close Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_close" ()
    Public Declare Function B_DMC_01_pci_initial Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_pci_initial" (ByVal CardNo As UShort) As Short
    Public Declare Function B_DMC_01_get_card_version Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_card_version" (ByVal CardNo As UShort, ByRef ver As UShort) As Short

    'Card Operate
    Public Declare Function B_DMC_01_initial_bus Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_initial_bus" (ByVal CardNo As UShort) As Short
    Public Declare Function B_DMC_01_initial_bus2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_initial_bus2" () As Short
    Public Declare Function B_DMC_01_start_ring Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ring" (ByVal CardNo As UShort, ByVal RingNo As Byte) As Short
    Public Declare Function B_DMC_01_get_device_table Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_device_table" (ByVal CardNo As UShort, ByRef value As UShort) As Short
    Public Declare Function B_DMC_01_get_node_table Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_node_table" (ByVal CardNo As UShort, ByRef NodeIDTable As UInteger) As Short
    Public Declare Function B_DMC_01_get_cycle_time Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_cycle_time" (ByVal CardNo As UShort, ByRef time As Integer) As Short
    Public Declare Function B_DMC_01_check_card_running Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_check_card_running" (ByVal CardNo As UShort, ByRef running As UShort) As Short
    Public Declare Function B_DMC_01_reset_card Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_reset_card" (ByVal CardNo As UShort) As Short
    Public Declare Function B_DMC_01_check_nodeno Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_check_nodeno" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef exist As UShort) As Short
    Public Declare Function B_DMC_01_get_master_connect_status Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_master_connect_status" (ByVal CardNo As UShort, ByRef Protocal As UShort) As Short
    Public Declare Function B_DMC_01_get_mailbox_Error Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_mailbox_Error" (ByVal CardNo As UShort, ByRef error_cnt As UInteger) As Short
    Public Declare Function B_DMC_01_get_mailbox_cnt Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_mailbox_cnt" (ByVal CardNo As UShort, ByRef PC_cnt As UInteger, ByRef DSP_cnt As UInteger) As Short
    Public Declare Function B_DMC_01_get_dsp_cnt Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_dsp_cnt" (ByVal CardNo As UShort, ByRef int_cnt As UInteger, ByRef main_cnt As UInteger) As Short
    Public Declare Function B_DMC_01_set_dio_output Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_dio_output" (ByVal CardNo As UShort, ByVal On_Off As UShort) As Short
    Public Declare Function B_DMC_01_get_dio_output Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_dio_output" (ByVal CardNo As UShort, ByRef On_Off As UShort) As Short
    Public Declare Function B_DMC_01_get_dio_input Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_dio_input" (ByVal CardNo As UShort, ByRef On_Off As UShort) As Short

    '/SDO 
    Public Declare Function B_DMC_01_check_canopen_lock Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_check_canopen_lock" (ByVal CardNo As UShort, ByRef lock As UShort) As Short
    Public Declare Function B_DMC_01_get_canopen_ret Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_canopen_ret" (ByVal CardNo As UShort, ByRef COBID As UShort, ByRef value As Byte) As Short
    Public Declare Function B_DMC_01_set_pdo_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_pdo_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Enable As UShort) As Short
    Public Declare Function B_DMC_01_send_message Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_send_message" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Index As UShort, ByVal SubIdx As UShort, ByVal DataType As UShort, ByVal Value0 As UShort, ByVal Value1 As UShort, ByVal Value2 As UShort, ByVal Value3 As UShort) As Short
    Public Declare Function B_DMC_01_send_message2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_send_message2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Index As UShort, ByVal SubIdx As UShort, ByVal DataType As UShort, ByVal Value0 As UShort, ByVal Value1 As UShort, ByVal Value2 As UShort, ByVal Value3 As UShort) As Short
    Public Declare Function B_DMC_01_send_message3 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_send_message3" (ByVal CardNo As Short, ByRef Index As UShort, ByRef SubIdx As UShort, ByRef DataType As UShort, ByRef Value0 As UShort, ByRef Value1 As UShort, ByRef Value2 As UShort, ByRef Value3 As UShort) As Short
    Public Declare Function B_DMC_01_reset_sdo_choke Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_reset_sdo_choke" (ByVal CardNo As UShort) As Short
    Public Declare Function B_DMC_01_get_sdo_retry_history Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_sdo_retry_history" (ByVal CardNo As UShort, ByRef cnt As UInteger) As Short
    Public Declare Function B_DMC_01_read_message Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_read_message" (ByVal CardNo As Short, ByRef Cmd As UShort, ByRef COBID As UShort, ByRef DataType As UShort, ByRef Value0 As UShort, ByRef Value1 As UShort, ByRef Value2 As UShort, ByRef Value3 As UShort) As Short
    Public Declare Function B_DMC_01_read_message2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_read_message2" (ByVal CardNo As Short, ByVal NodeID As UShort, ByRef Cmd As UShort, ByRef COBID As UShort, ByRef DataType As UShort, ByRef Value0 As UShort, ByRef Value1 As UShort, ByRef Value2 As UShort, ByRef Value3 As UShort, ByRef cnt As UShort) As Short
    Public Declare Function B_DMC_01_get_message Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_message" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Index As UShort, ByVal SubIdx As UShort, ByRef Cmd As UShort, ByRef COBID As UShort, ByRef DataType As UShort, ByRef Value0 As UShort, ByRef Value1 As UShort, ByRef Value2 As UShort, ByRef Value3 As UShort) As Short

    'SDO Motion PP mode
    Public Declare Function B_DMC_01_set_sdo_driver_speed_profile Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_sdo_driver_speed_profile" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal MaxVel As UInteger, ByVal acc As Double, ByVal dec As Double) As Short
    Public Declare Function B_DMC_01_start_sdo_driver_r_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sdo_driver_r_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Distance As Integer) As Short
    Public Declare Function B_DMC_01_start_sdo_driver_a_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sdo_driver_a_move" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Position As Integer) As Short
    Public Declare Function B_DMC_01_start_sdo_driver_new_position_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sdo_driver_new_position_move" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Position As Integer, ByVal abs_rel As UShort) As Short

    'SDO Motion Home mode
    Public Declare Function B_DMC_01_set_home_config Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_home_config" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Mode As UShort, ByVal offset As Integer, ByVal lowSpeed As UShort, ByVal highSpeed As UShort, ByVal acc As Double) As Short
    Public Declare Function B_DMC_01_set_home_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_home_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short
    Public Declare Function B_DMC_01_escape_home_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_escape_home_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short

    'Motion PDO Command Control
    Public Declare Function B_DMC_01_ipo_set_svon Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_ipo_set_svon" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal ON_OFF As UShort) As Short

    'Motion Single Axis
    Public Declare Function B_DMC_01_motion_cnt Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_motion_cnt" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef pc_mc_cnt As UShort, ByRef dsp_mc_cnt As UShort) As Short
    Public Declare Function B_DMC_01_start_tr_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_p_change Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_p_change" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal NewPos As Integer) As Short
    Public Declare Function B_DMC_01_v_change Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_v_change" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal NewSpeed As Integer, ByVal sec As Double) As Short
    Public Declare Function B_DMC_01_start_tr_move_2seg Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_move_2seg" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_move_2seg Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_move_2seg" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_move_2seg Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_move_2seg" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_move_2seg Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_move_2seg" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_tr_move_2seg2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_move_2seg2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_move_2seg2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_move_2seg2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_move_2seg2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_move_2seg2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_move_2seg2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_move_2seg2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short

    '2 Axes Linear move
    Public Declare Function B_DMC_01_start_tr_move_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_move_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_move_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_move_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_move_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_move_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_move_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_move_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '2 Axes Circle Move
    'Angle>0:CW..Angle<0:CCW   //Center Point ,Angle
    Public Declare Function B_DMC_01_start_tr_arc_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_arc_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_arc_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_arc_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_arc_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_arc_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_arc_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_arc_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    'Angle>0:CW..Angle<0:CCW   //End Point ,Angle
    Public Declare Function B_DMC_01_start_tr_arc2_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_arc2_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_arc2_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_arc2_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_arc2_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_arc2_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_arc2_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_arc2_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    'Dir=1:CW..Dir=0:CCW   //End Point ,Center Point
    Public Declare Function B_DMC_01_start_tr_arc3_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_arc3_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_arc3_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_arc3_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_arc3_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_arc3_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_arc3_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_arc3_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '3 Axes Linear move
    Public Declare Function B_DMC_01_start_tr_move_xyz Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_move_xyz" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_move_xyz Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_move_xyz" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_move_xyz Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_move_xyz" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_move_xyz Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_move_xyz" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '3 Axes Heli move Dir=1:CW..Dir=0:CCW
    Public Declare Function B_DMC_01_start_tr_heli_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_tr_heli_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sr_heli_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sr_heli_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_ta_heli_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_ta_heli_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_start_sa_heli_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_sa_heli_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '/VELOCITY MOVE Dir=1:----..Dir=0:++++
    Public Declare Function B_DMC_01_tv_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_tv_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Dir As Short) As Short
    Public Declare Function B_DMC_01_sv_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_sv_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Dir As Short) As Short

    Public Declare Function B_DMC_01_get_motion_error_code Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_motion_error_code" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef error_code As Short) As Short
    Public Declare Function B_DMC_01_get_motion_error_cnt Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_motion_error_cnt" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef error_cnt As Short) As Short

    'Motion Stop
    Public Declare Function B_DMC_01_emg_stop Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_emg_stop" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short
    Public Declare Function B_DMC_01_sd_stop Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_sd_stop" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_sd_abort Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_sd_abort" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Tdec As Double) As Short

    'Motion Status
    Public Declare Function B_DMC_01_motion_done Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_motion_done" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef MC_status As UShort) As Short
    Public Declare Function B_DMC_01_motion_status Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_motion_status" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef MC_status As UInteger) As Short
    Public Declare Function B_DMC_01_set_interrutp_buffer Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_interrutp_buffer" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short

    'Motion Counter Operating
    Public Declare Function B_DMC_01_get_command Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_command" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef cmd As Integer) As Short
    Public Declare Function B_DMC_01_get_target_pos Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_target_pos" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef pos As Integer) As Short
    Public Declare Function B_DMC_01_get_current_speed Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_current_speed" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef speed As Integer) As Short
    Public Declare Function B_DMC_01_set_position Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_position" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal pos As Integer) As UShort
    Public Declare Function B_DMC_01_set_command Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_command" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal cmd As Integer) As Short
    Public Declare Function B_DMC_01_get_position Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_position" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef pos As Integer) As Short
    Public Declare Function B_DMC_01_get_current_speed_rpm Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_current_speed_rpm" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef rpm As Integer) As Short

    '////Add new 091103
    Public Declare Function B_DMC_01_get_buffer_length Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_buffer_length" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef bufferLength As UShort) As Short
    Public Declare Function B_DMC_01_set_gear Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_gear" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal numerator As Short, ByVal denominator As Short, ByVal Enable As UShort) As Short


    'Torqur Mode
    Public Declare Function B_DMC_01_set_torque_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_torque_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal slope As UInteger) As Short
    Public Declare Function B_DMC_01_set_torque Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_torque" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal ratio As Integer) As Short
    Public Declare Function B_DMC_01_set_torque_stop Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_torque_stop" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal tor_stop As UShort) As Short
    Public Declare Function B_DMC_01_set_torque_velocity_feed_forward Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_torque_velocity_feed_forward" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal velocity_feed_forward As UInteger) As Short
    Public Declare Function B_DMC_01_set_torque_velocity_limit Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_torque_velocity_limit" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal velocity_limit As UInteger) As Short

    'Velocity Mode
    Public Declare Function B_DMC_01_set_velocity_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_velocity_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    Public Declare Function B_DMC_01_set_velocity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_velocity" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal rpm As Integer) As Short
    Public Declare Function B_DMC_01_set_velocity_stop Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_velocity_stop" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal vel_stop As UShort) As Short
    Public Declare Function B_DMC_01_set_velocity_torque_feed_forward Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_velocity_torque_feed_forward" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal torque_feed_forward As UInteger) As Short
    Public Declare Function B_DMC_01_set_velocity_torque_limit Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_velocity_torque_limit" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal torque_limit As UInteger) As Short
    '
    Public Declare Function B_DMC_01_get_torque Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_torque" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef torque As Short) As Short
    Public Declare Function B_DMC_01_get_rpm Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_rpm" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef rpm As Short) As Short

    'read servo parameter
    Public Declare Function B_DMC_01_read_servo_parameter Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_read_servo_parameter" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal group As UShort, ByVal idx As UShort, ByRef data As UInteger) As Short

    'write sevvo parameter
    Public Declare Function B_DMC_01_write_servo_parameter Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_write_servo_parameter" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal group As UShort, ByVal idx As UShort, ByVal data As UInteger) As Short

    'Reset Alm
    Public Declare Function B_DMC_01_set_ralm Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_ralm" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short
    Public Declare Function B_DMC_01_set_ralm_servo_all Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_ralm_servo_all" (ByVal CardNo As UShort) As Short
    Public Declare Function B_DMC_01_get_alm_code Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_alm_code" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef alm_code As UInteger) As Short
    Public Declare Function B_DMC_01_master_alm_code Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_master_alm_code" (ByVal CardNo As UShort, ByRef alm_code As UShort) As Short
    Public Declare Function B_DMC_01_slave_error Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_slave_error" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef alm_cnt As UShort) As Short

    'MISC
    Public Declare Function B_misc_app_get_circle_endpoint Lib "PCI_DMC_01_x64.dll" Alias "_misc_app_get_circle_endpoint" (ByVal Start_X As Integer, ByVal Start_Y As Integer, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Angle As Double, ByRef end_x As Integer, ByRef end_y As Integer) As Short
    Public Declare Function B_misc_app_get_circle_center_point Lib "PCI_DMC_01_x64.dll" Alias "_misc_app_get_circle_center_point" (ByVal Start_X As Integer, ByVal Start_Y As Integer, ByVal End_x As Integer, ByVal End_y As Integer, ByVal Angle As Double, ByRef Center_X As Integer, ByRef Center_Y As Integer) As Short
    Public Declare Function B_misc_set_record_debuging Lib "PCI_DMC_01_x64.dll" Alias "_misc_set_record_debuging" (ByVal enable As UShort) As Short
    Public Declare Function B_misc_open_record_debuging_file Lib "PCI_DMC_01_x64.dll" Alias "_misc_open_record_debuging_file" (ByVal file_name As String, ByVal open As UShort) As Short
    Public Declare Function B_misc_security Lib "PCI_DMC_01_x64.dll" Alias "_misc_security" (ByVal OtherWord0 As UInteger, ByVal OtherWord1 As UInteger, ByVal SyntekWord0 As UInteger, ByVal SyntekWord1 As UInteger, ByRef Password0 As UInteger, ByRef Password1 As UInteger, ByRef Password2 As UInteger, ByRef Password3 As UInteger) As Short
    Public Declare Function B_misc_slave_get_serialno Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_get_serialno" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef SerialNO As UInteger) As Short
    Public Declare Function B_misc_slave_check_verifykey Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_check_verifykey" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef VerifyKey As UInteger, ByRef Lock_state As UShort) As Short
    Public Declare Function B_misc_slave_check_userpassword Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_check_userpassword" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef Password_data As UInteger, ByRef Password_state As UShort) As Short
    Public Declare Function B_misc_slave_write_userpassword Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_write_userpassword" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef Password_data As UInteger) As Short
    Public Declare Function B_misc_slave_write_verifykey Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_write_verifykey" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef VerifyKey As UInteger) As Short
    Public Declare Function B_misc_slave_user_data_buffer_write Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_user_data_buffer_write" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Address As UShort, ByRef Data As UInteger) As Short
    Public Declare Function B_misc_slave_user_data_to_flash Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_user_data_to_flash" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short
    Public Declare Function B_misc_slave_user_data_buffer_read Lib "PCI_DMC_01_x64.dll" Alias "_misc_slave_user_data_buffer_read" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Address As UShort, ByRef Data As UInteger) As Short
    Public Declare Function B_misc_app_get_spiral_endpoint Lib "PCI_DMC_01_x64.dll" Alias "_misc_app_get_spiral_endpoint" (ByVal start_X As Integer, ByVal start_Y As Integer, ByVal center_X As Integer, ByVal center_Y As Integer, ByVal spiral_interval As Integer, ByVal spiral_angle As Integer, ByRef end_x As Integer, ByRef end_y As Integer) As Short

    '////////RM IO
    Public Declare Function B_DMC_01_get_rm_input_value Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_rm_input_value" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal port As UShort, ByRef value As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_input_filter Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_input_filter" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal port As UShort, ByVal value As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_input_filter_enable Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_input_filter_enable" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal port As UShort, ByVal enable As Short) As Short
    Public Declare Function B_DMC_01_set_rm_output_value Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_output_value" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal port As UShort, ByVal value As UShort) As Short
    Public Declare Function B_DMC_01_get_rm_output_value Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_rm_output_value" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal port As UShort, ByRef value As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_output_value_error_handle Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_output_value_error_handle" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal port As UShort, ByVal value As UShort) As Short
    Public Declare Function B_DMC_01_get_rm_output_value_error_handle Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_rm_output_value_error_handle" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal port As UShort, ByRef value As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_output_active Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_output_active" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Enable As UShort) As Short

    '///////RM64MN MPG 
    Public Declare Function B_DMC_01_set_rm_mpg_axes_enable Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_mpg_axes_enable" (ByVal CardNo As UShort, ByVal MasterNodeID As UShort, ByVal MasterSlotID As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal enable As UShort, ByVal pulser_ratio As UShort, ByRef ratio As UInteger, ByRef slop As UInteger) As Short
    Public Declare Function B_DMC_01_set_rm_mpg_axes_enable2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_mpg_axes_enable2" (ByVal CardNo As UShort, ByVal MasterNodeID As UShort, ByVal MasterSlotID As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal enable As UShort, ByVal pulser_ratio As UShort, ByRef ratio As UInteger, ByRef slop As UInteger, ByRef denominator As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_jog_axes_enable Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_jog_axes_enable" (ByVal CardNo As UShort, ByVal MasterNodeID As UShort, ByVal MasterSlotID As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal enable As UShort, ByVal jog_mode As UShort, ByRef jog_speed As Integer, ByRef sec As Double) As Short

    '////////
    Public Declare Function B_DMC_01_command_buf_clear Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_command_buf_clear" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short
    Public Declare Function B_DMC_01_buf_dwell Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_buf_dwell" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal dwell_cnt As Integer) As Short

    'SYNC Move
    Public Declare Function B_DMC_01_sync_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_sync_move" (ByVal CardNo As Short) As Short
    Public Declare Function B_DMC_01_sync_move_config Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_sync_move_config" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal enable As Short) As Short





    '//////SOFT LIMIT
    Public Declare Function B_DMC_01_set_soft_limit Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_soft_limit" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal PLimit As Integer, ByVal NLimit As Integer) As Short
    Public Declare Function B_DMC_01_enable_soft_limit Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_enable_soft_limit" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Action As Short) As Short
    'Action =1 emg stop
    'Action =2 sd stop
    Public Declare Function B_DMC_01_disable_soft_limit Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_disable_soft_limit" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort) As Short
    Public Declare Function B_DMC_01_get_soft_limit_status Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_soft_limit_status" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef PLimit_sts As UShort, ByRef NLimit_sts As UShort) As Short



    'Get Slave Type
    Public Declare Function B_DMC_01_get_devicetype Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_devicetype" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef DeviceType As UInteger, ByRef IdentityObject As UInteger) As Short

    'Get Slave version
    Public Declare Function B_DMC_01_get_slave_version Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_slave_version" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef version As UShort) As Short


    'Monitor Parameter
    Public Declare Function B_DMC_01_set_monitor Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_monitor" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal monitorw As UShort) As Short
    Public Declare Function B_DMC_01_get_monitor Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_monitor" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef value As UInteger) As Short
    Public Declare Function B_DMC_01_get_servo_command Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_servo_command" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef servo_cmd As UInteger) As Short
    Public Declare Function B_DMC_01_get_servo_DI Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_servo_DI" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef servo_DI As UShort) As Short
    Public Declare Function B_DMC_01_get_servo_DO Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_servo_DO" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef servo_DO As UShort) As Short

    'DIO Active Buffer
    Public Declare Function B_DMC_01_set_trigger_buf_function Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_trigger_buf_function" (ByVal CardNo As Short, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal enable As UShort) As Short

    Public Declare Function B_DMC_01_multi_axes_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_multi_axes_move" (ByVal CardNo As UShort, ByVal AxisNum As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByRef DistArrary As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_spiral_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_spiral_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal spiral_interval As Integer, ByVal spiral_angle As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_spiral2_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_spiral2_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal center_x As Integer, ByVal center_y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal dir As UShort, ByVal circlenum As UShort, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short


    '04_PI Special Function
    Public Declare Function B_DMC_01_set_rm_04pi_ipulser_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_04pi_ipulser_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal mode As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_04pi_opulser_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_04pi_opulser_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal mode As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_04pi_svon_polarity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_04pi_svon_polarity" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal polarity As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_04pi_DO2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_04pi_DO2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal ON_OFF As UShort) As Short
    Public Declare Function B_DMC_01_04pi_set_poweron Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_04pi_set_poweron" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal ON_OFF As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_04pi_homing_ratio Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_04pi_homing_ratio" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal ratio As UShort) As Short

    Public Declare Function B_DMC_01_rm_04pi_get_MEL_polarity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_get_MEL_polarity" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef data As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_set_MEL_polarity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_set_MEL_polarity" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal inverse As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_get_PEL_polarity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_get_PEL_polarity" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef data As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_set_PEL_polarity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_set_PEL_polarity" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal inverse As UShort) As Short

    'Motion Single Axis

    Public Declare Function B_DMC_01_rm_04pi_md1_start_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_v_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_v_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal dir As Short, ByVal m_curve As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_start_line2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_line2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef SlotID As UShort, ByRef Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_start_arc Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_arc" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef SlotID As UShort, ByRef Center As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_start_line3 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_line3" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef SlotID As UShort, ByRef Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_start_line4 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_line4" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef SlotID As UShort, ByRef Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_start_arc2 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_arc2" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef SlotID As UShort, ByRef End_Pos As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_start_arc3 Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_arc3" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef SlotID As UShort, ByRef Center As Integer, ByRef End_Pos As Integer, ByVal dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_start_heli Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_start_heli" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef SlotID As UShort, ByRef Center As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal dir As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_set_gear Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_set_gear" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal numerator As Short, ByVal denominator As Short, ByVal Enable As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_p_change Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_p_change" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal NewPos As Integer) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_v_change Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_v_change" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal NewSpeed As Integer, ByVal sec As Double) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_set_soft_limit Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_set_soft_limit" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal PLimit As Integer, ByVal NLimit As Integer, ByVal Enable As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_get_soft_limit_status Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_get_soft_limit_status" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef NLimit_status As UShort, ByRef PLimit_status As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_set_sld Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_set_sld" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal enable As Short, ByVal sd_logic As Short, ByVal mode As Short) As Short
    Public Declare Function B_DMC_01_04pi_md1_get_mc_error_code Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_04pi_md1_get_mc_error_code" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef error_code As UShort) As Short
    Public Declare Function B_DMC_01_set_rm_04pi_ref_counter Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rm_04pi_ref_counter" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal mode As UShort) As Short
    Public Declare Function B_DMC_01_rm_04PI_get_buffer Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04PI_get_buffer" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef bufferLength As UShort) As Short
    Public Declare Function B_DMC_01_rm_04pi_md1_get_mc_error_code Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04pi_md1_get_mc_error_code" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef error_code As UShort) As Short

    Public Declare Function B_DMC_01_link_interrupt Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_link_interrupt" (ByVal CardNo As UShort, ByVal lpCallBackProc As Integer) As Short
    Public Declare Function B_DMC_01_set_int_factor Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_int_factor" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal int_factor As UShort) As Short
    Public Declare Function B_DMC_01_int_enable Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_int_enable" (ByVal CardNo As UShort, ByVal NodeID As UShort) As Short
    Public Declare Function B_DMC_01_get_int_count Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_int_count" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef count As UShort) As Short
    Public Declare Function B_DMC_01_int_disable Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_int_disable" (ByVal CardNo As UShort, ByVal NodeID As UShort) As Short
    Public Declare Function B_DMC_01_get_int_status Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_int_status" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByRef event_int_status As UShort) As Short


    Public Declare Function B_DMC_01_read_security Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_read_security" (ByVal CardNo As UShort, ByVal page As UShort, ByRef B_array As UShort) As Short
    Public Declare Function B_DMC_01_read_security_status Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_read_security_status" (ByVal CardNo As UShort, ByRef status As UShort) As Short
    Public Declare Function B_DMC_01_write_security_status Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_write_security_status" (ByVal CardNo As UShort, ByVal status As UShort) As Short
    Public Declare Function B_DMC_01_write_security Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_write_security" (ByVal CardNo As UShort, ByVal page As UShort, ByRef B_array As UShort) As Short


    Public Declare Function B_DMC_01_check_userpassword Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_check_userpassword" (ByVal CardNo As UShort, ByRef password_data As UInteger, ByRef password_state As UShort) As Short
    Public Declare Function B_DMC_01_write_userpassword Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_write_userpassword" (ByVal CardNo As UShort, ByRef password_data As UInteger) As Short
    Public Declare Function B_DMC_01_check_verifykey Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_check_verifykey" (ByVal CardNo As UShort, ByRef VerifyKey As UInteger, ByRef state As UShort) As Short
    Public Declare Function B_DMC_01_write_verifykey Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_write_verifykey" (ByVal CardNo As UShort, ByRef verifykey As UInteger) As Short
    Public Declare Function B_DMC_01_read_serialno Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_read_serialno" (ByVal CardNo As UShort, ByRef SerialNo As UInteger) As Short


    Public Declare Function B_DMC_01_rm_04da_set_output_value Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_set_output_value" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal value As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_get_return_code Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_get_return_code" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef returncode As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_set_output_range Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_set_output_range" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal range As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_set_output_enable Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_set_output_enable" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal enable As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_set_output_overrange Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_set_output_overrange" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal on_off As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_set_output_error_clear Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_set_output_error_clear" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal on_off As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_read_control_register Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_read_control_register" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef control_register_data As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_get_output_value Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_get_output_value" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef value As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_set_output_error_handle Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_set_output_error_handle" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal on_off As UShort) As Short
    Public Declare Function B_DMC_01_rm_04da_set_output_offset_value Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_set_output_offset_value" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal value As Short) As Short
    Public Declare Function B_DMC_01_rm_04da_get_output_offset_value Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_get_output_offset_value" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef value As Short) As Short
    Public Declare Function B_DMC_01_rm_04da_read_data Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_rm_04da_read_data" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef data As UShort) As Short

    Public Declare Function B_DMC_01_set_04ad_input_range Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_04ad_input_range" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal range As UShort) As Short
    Public Declare Function B_DMC_01_get_04ad_input_range Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_04ad_input_range" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef range As UShort) As Short
    Public Declare Function B_DMC_01_set_04ad_conversion_time Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_04ad_conversion_time" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal mode As UShort) As Short
    Public Declare Function B_DMC_01_get_04ad_conversion_time Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_04ad_conversion_time" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByRef mode As UShort) As Short
    Public Declare Function B_DMC_01_get_04ad_data Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_04ad_data" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef value As UShort) As Short
    Public Declare Function B_DMC_01_set_04ad_average_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_04ad_average_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal mode As UShort) As Short
    Public Declare Function B_DMC_01_get_04ad_average_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_04ad_average_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByRef mode As UShort) As Short
    Public Declare Function B_DMC_01_set_04ad_input_enable Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_04ad_input_enable" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal channelno As UShort, ByVal ON_OFF As UShort) As Short


    Public Declare Function B_DMC_01_start_rline_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_rline_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal pos1_x As Integer, ByVal pos1_y As Integer, ByVal pos2_x As Integer, ByVal pos2_y As Integer, ByVal mode As UShort, ByVal param As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_rline_xyz Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_rline_xyz" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal pos1_x As Integer, ByVal pos1_y As Integer, ByVal pos1_z As Integer, ByVal pos2_x As Integer, ByVal pos2_y As Integer, ByVal pos2_z As Integer, ByVal mode As UShort, ByVal param As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short


    Public Declare Function B_DMC_01_set_group Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_group" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal NodeID_Num As UShort, ByVal enable As UShort) As Short


    Public Declare Function B_DMC_01_speed_continue Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_speed_continue" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal enable As UShort) As Short
    Public Declare Function B_DMC_01_speed_continue_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_speed_continue_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal mode As UShort) As Short
    Public Declare Function B_DMC_01_speed_continue_combine_ratio Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_speed_continue_combine_ratio" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal ratio As UShort) As Short

    '20110628
    Public Declare Function B_DMC_01_set_rline_speed_rate Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_rline_speed_rate" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal rate As UShort) As Short
    Public Declare Function B_DMC_01_set_sd_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_sd_mode" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal mode As UShort) As Short

    Public Declare Function B_DMC_01_set_scurve_rate Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_scurve_rate" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal scurve_rate As UShort) As Short




    '20110630
    Public Declare Function B_DMC_01_enable_dda_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_enable_dda_mode" (ByVal CardNo As UShort, ByVal enable As UShort) As Short
    Public Declare Function B_DMC_01_set_dda_data Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_dda_data" (ByVal CardNo As UShort, ByRef abs_pos As UInteger) As Short
    Public Declare Function B_DMC_01_get_dda_cnt Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_dda_cnt" (ByVal CardNo As UShort, ByRef dda_cnt As UShort) As Short



    '20110919
    Public Declare Function B_DMC_01_feedrate_overwrite Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_feedrate_overwrite" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Mode As UShort, ByVal New_Speed As Integer, ByVal sec As Double) As Short


    '20111003
    Public Declare Function B_DMC_01_start_v3_move Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_move" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_move_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_move_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_arc_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_arc_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_arc2_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_arc2_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal End_X As Integer, ByVal End_Y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_arc3_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_arc3_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal End_x As Integer, ByVal End_y As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_move_xyz Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_move_xyz" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_heli_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_heli_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal Dir As Short, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_multi_axes Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_multi_axes" (ByVal CardNo As UShort, ByVal AxisNum As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByRef DistArrary As Integer, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_spiral_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_spiral_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal Center_X As Integer, ByVal Center_Y As Integer, ByVal spiral_interval As Integer, ByVal spiral_angle As UInteger, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_spiral2_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_spiral2_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal center_x As Integer, ByVal center_y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal dir As UShort, ByVal circlenum As UShort, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_rline_xy Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_rline_xy" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal pos1_x As Integer, ByVal pos1_y As Integer, ByVal pos2_x As Integer, ByVal pos2_y As Integer, ByVal mode As UShort, ByVal param As Double, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short
    Public Declare Function B_DMC_01_start_v3_rline_xyz Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_start_v3_rline_xyz" (ByVal CardNo As UShort, ByRef NodeID As UShort, ByRef SlotID As UShort, ByVal pos1_x As Integer, ByVal pos1_y As Integer, ByVal pos1_z As Integer, ByVal pos2_x As Integer, ByVal pos2_y As Integer, ByVal pos2_z As Integer, ByVal mode As UShort, ByVal param As Double, ByVal StrVel As Integer, ByVal ConstVel As Integer, ByVal EndVel As Integer, ByVal Tphase1 As Double, ByVal Tphase2 As Double, ByVal m_curve As UShort, ByVal m_r_a As UShort) As Short

    Public Declare Function B_DMC_01_get_fifo_cnt Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_fifo_cnt" (ByVal CardNo As UShort, ByRef fifo_cnt As UShort) As Short


    Public Declare Function B_DMC_01_liner_speed_master Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_liner_speed_master" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal Mode As UShort) As Short


    Public Declare Function B_DMC_01_enable_record_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_enable_record_mode" (ByVal CardNo As UShort, ByVal enable As UShort, ByVal mode As UShort) As Short
    Public Declare Function B_DMC_01_get_record_data Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_get_record_data" (ByVal CardNo As UShort, ByRef record_data As UInteger) As Short
    Public Declare Function B_DMC_01_enable_6x_mode Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_enable_6x_mode" (ByVal CardNo As UShort, ByVal enable As UShort) As Short

    '20111206
    Public Declare Function B_DMC_01_set_dec_acceleration Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_dec_acceleration" (ByVal CardNo As UShort, ByVal NodeID As UShort, ByVal SlotID As UShort, ByVal pss As Double) As Short

    '20220413 脈波卡用
    Public Declare Function B_DMC_01_set_01ph_alm_polarity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_01ph_alm_polarity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal polarity As Short) As Short
    Public Declare Function B_DMC_01_set_01ph_org_polarity Lib "PCI_DMC_01_x64.dll" Alias "_DMC_01_set_01ph_org_polarity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal polarity As Short) As Short


#End Region
    '#Region "Public Declare Function for 32 bit"
    '    Declare Function B_DMC_01_open Lib "PCI_DMC_01.dll" Alias "_DMC_01_open" (ByRef existcard As Short) As Short
    '    Declare Function B_DMC_01_get_CardNo_seq Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_CardNo_seq" (ByVal CardNo_seq As Short, ByRef CardNo As Short) As Short
    '    Declare Sub B_DMC_01_close Lib "PCI_DMC_01.dll" Alias "_DMC_01_close" ()
    '    Declare Function B_DMC_01_pci_initial Lib "PCI_DMC_01.dll" Alias "_DMC_01_pci_initial" (ByVal CardNo As Short) As Short
    '    'Card Operate
    '    Declare Function B_DMC_01_initial_bus Lib "PCI_DMC_01.dll" Alias "_DMC_01_initial_bus" (ByVal CardNo As Short) As Short
    '    Declare Function B_DMC_01_initial_bus2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_initial_bus2" () As Short
    '    Declare Function B_DMC_01_start_ring Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ring" (ByVal CardNo As Short, ByVal RingNo As Short) As Short
    '    Declare Function B_DMC_01_get_device_table Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_device_table" (ByVal CardNo As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_get_node_table Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_node_table" (ByVal CardNo As Short, ByRef NodeIDTable As Integer) As Short
    '    Declare Function B_DMC_01_get_cycle_time Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_cycle_time" (ByVal CardNo As Short, ByRef time As Integer) As Short
    '    Declare Function B_DMC_01_check_card_running Lib "PCI_DMC_01.dll" Alias "_DMC_01_check_card_running" (ByVal CardNo As Short, ByRef running As Short) As Short
    '    Declare Function B_DMC_01_reset_card Lib "PCI_DMC_01.dll" Alias "_DMC_01_reset_card" (ByVal CardNo As Short) As Short
    '    Declare Function B_DMC_01_check_nodeno Lib "PCI_DMC_01.dll" Alias "_DMC_01_check_nodeno" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef exist As Short) As Short
    '    Declare Function B_DMC_01_get_master_connect_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_master_connect_status" (ByVal CardNo As Short, ByRef Protocal As Short) As Short
    '    Declare Function B_DMC_01_get_mailbox_Error Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_mailbox_Error" (ByVal CardNo As Short, ByRef error_cnt As Integer) As Short
    '    Declare Function B_DMC_01_get_mailbox_cnt Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_mailbox_cnt" (ByVal CardNo As Short, ByRef PC_cnt As Integer, ByRef DSP_cnt As Integer) As Short
    '    Declare Function B_DMC_01_get_dsp_cnt Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_dsp_cnt" (ByVal CardNo As Short, ByRef int_cnt As Integer, ByRef main_cnt As Integer) As Short
    '    Declare Function B_DMC_01_set_dio_output Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_dio_output" (ByVal CardNo As Short, ByVal ON_OFF As Short) As Short
    '    Declare Function B_DMC_01_get_dio_output Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_dio_output" (ByVal CardNo As Short, ByRef ON_OFF As Short) As Short
    '    Declare Function B_DMC_01_get_dio_input Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_dio_input" (ByVal CardNo As Short, ByRef ON_OFF As Short) As Short
    '    '/SDO 
    '    Declare Function B_DMC_01_check_canopen_lock Lib "PCI_DMC_01.dll" Alias "_DMC_01_check_canopen_lock" (ByVal CardNo As Short, ByRef B_lock As Short) As Short
    '    Declare Function B_DMC_01_get_canopen_ret Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_canopen_ret" (ByVal CardNo As Short, ByRef COBID As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_set_pdo_mode Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_pdo_mode" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal enable As Short) As Short
    '    Declare Function B_DMC_01_send_message Lib "PCI_DMC_01.dll" Alias "_DMC_01_send_message" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Index As Short, ByVal SubIdx As Short, ByVal DataType As Short, ByVal Value0 As Short, ByVal Value1 As Short, ByVal Value2 As Short, ByVal Value3 As Short) As Short
    '    Declare Function B_DMC_01_send_message2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_send_message2" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Index As Short, ByVal SubIdx As Short, ByVal DataType As Short, ByVal Value0 As Short, ByVal Value1 As Short, ByVal Value2 As Short, ByVal Value3 As Short) As Short
    '    Declare Function B_DMC_01_send_message3 Lib "PCI_DMC_01.dll" Alias "_DMC_01_send_message3" (ByVal CardNo As Short, ByRef Index As Short, ByRef SubIdx As Short, ByRef DataType As Short, ByRef Value0 As Short, ByRef Value1 As Short, ByRef Value2 As Short, ByRef Value3 As Short) As Short
    '    Declare Function B_DMC_01_reset_sdo_choke Lib "PCI_DMC_01.dll" Alias "_DMC_01_reset_sdo_choke" (ByVal CardNo As Short) As Short
    '    Declare Function B_DMC_01_get_sdo_retry_history Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_sdo_retry_history" (ByVal CardNo As Short, ByRef cnt As Integer) As Short
    '    Declare Function B_DMC_01_read_message Lib "PCI_DMC_01.dll" Alias "_DMC_01_read_message" (ByVal CardNo As Short, ByRef cmd As Short, ByRef COBID As Short, ByRef DataType As Short, ByRef Value0 As Short, ByRef Value1 As Short, ByRef Value2 As Short, ByRef Value3 As Short) As Short
    '    Declare Function B_DMC_01_read_message2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_read_message2" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef cmd As Short, ByRef COBID As Short, ByRef DataType As Short, ByRef Value0 As Short, ByRef Value1 As Short, ByRef Value2 As Short, ByRef Value3 As Short, ByRef cnt As Short) As Short
    '    Declare Function B_DMC_01_get_message Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_message" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Index As Short, ByVal SubIdx As Short, ByRef cmd As Short, ByRef COBID As Short, ByRef DataType As Short, ByRef Value0 As Short, ByRef Value1 As Short, ByRef Value2 As Short, ByRef Value3 As Short) As Short
    '    'SDO Motion PP mode


    '    Declare Function B_DMC_01_set_sdo_driver_speed_profile Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_sdo_driver_speed_profile" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal MaxVel As Integer, ByVal acc As Double, ByVal dec As Double) As Short
    '    Declare Function B_DMC_01_start_sdo_driver_r_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sdo_driver_r_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Distance As Integer) As Short
    '    Declare Function B_DMC_01_start_sdo_driver_a_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sdo_driver_a_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Position As Integer) As Short
    '    Declare Function B_DMC_01_start_sdo_driver_new_position_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sdo_driver_new_position_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Position As Integer, ByVal abs_rel As Short) As Short

    '    'SDO Motion Home mode
    '    Declare Function B_DMC_01_set_home_config Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_home_config" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal mode As Short, ByVal offset As Integer, ByVal lowSpeed As Short, ByVal highSpeed As Short, ByVal acc As Double) As Short
    '    Declare Function B_DMC_01_set_home_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_home_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short
    '    Declare Function B_DMC_01_escape_home_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_escape_home_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short

    '    'Motion PDO Command Control

    '    Declare Function B_DMC_01_ipo_set_svon Lib "PCI_DMC_01.dll" Alias "_DMC_01_ipo_set_svon" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal ON_OFF As Short) As Short

    '    'Motion Single Axis

    '    Declare Function B_DMC_01_start_tr_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sr_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_ta_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sa_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '    Declare Function B_DMC_01_p_change Lib "PCI_DMC_01.dll" Alias "_DMC_01_p_change" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal NewPos As Integer) As Short
    '    Declare Function B_DMC_01_v_change Lib "PCI_DMC_01.dll" Alias "_DMC_01_v_change" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal NewSpeed As Integer, ByVal sec As Double) As Short

    '    Declare Function B_DMC_01_start_tr_move_2seg Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_move_2seg" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sr_move_2seg Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_move_2seg" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_ta_move_2seg Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_move_2seg" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sa_move_2seg Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_move_2seg" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short

    '    Declare Function B_DMC_01_start_tr_move_2seg2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_move_2seg2" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sr_move_2seg2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_move_2seg2" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_ta_move_2seg2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_move_2seg2" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sa_move_2seg2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_move_2seg2" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal Dist2 As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal MaxVel2 As Integer, ByVal Tacc As Double, ByVal Tsec As Double, ByVal Tdec As Double) As Short





    '    '2 Axes Linear move
    '    Declare Function B_DMC_01_start_tr_move_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_move_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sr_move_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_move_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_ta_move_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_move_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sa_move_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_move_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '    '2 Axes Circle Move
    '    'Angle>0:CW..Angle<0:CCW   //Center Point ,Angle
    '    Declare Function B_DMC_01_start_tr_arc_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_arc_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sr_arc_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_arc_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_ta_arc_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_arc_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sa_arc_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_arc_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '    'Angle>0:CW..Angle<0:CCW   //End Point ,Angle
    '    Declare Function B_DMC_01_start_tr_arc2_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_arc2_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal end_x As Integer, ByVal end_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sr_arc2_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_arc2_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal end_x As Integer, ByVal end_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_ta_arc2_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_arc2_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal end_x As Integer, ByVal end_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sa_arc2_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_arc2_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal end_x As Integer, ByVal end_y As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '    'Dir=1:CW..Dir=0:CCW   //End Point ,Center Point
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_tr_arc3_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_arc3_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_sr_arc3_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_arc3_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_ta_arc3_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_arc3_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_sa_arc3_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_arc3_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '    '3 Axes Linear move
    '    Declare Function B_DMC_01_start_tr_move_xyz Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_move_xyz" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sr_move_xyz Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_move_xyz" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_ta_move_xyz Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_move_xyz" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_start_sa_move_xyz Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_move_xyz" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal DisX As Integer, ByVal DisY As Integer, ByVal DisZ As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '    '3 Axes Heli move Dir=1:CW..Dir=0:CCW
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_tr_heli_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_tr_heli_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_sr_heli_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sr_heli_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_ta_heli_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_ta_heli_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_sa_heli_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_sa_heli_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double) As Short

    '    '/VELOCITY MOVE Dir=1:----..Dir=0:++++
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_tv_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_tv_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal dir_Renamed As Short) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_sv_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_sv_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal dir_Renamed As Short) As Short

    '    Declare Function B_DMC_01_get_motion_error_code Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_motion_error_code" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef error_code As Short) As Short

    '    'Motion Stop
    '    Declare Function B_DMC_01_emg_stop Lib "PCI_DMC_01.dll" Alias "_DMC_01_emg_stop" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short
    '    Declare Function B_DMC_01_sd_stop Lib "PCI_DMC_01.dll" Alias "_DMC_01_sd_stop" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Tdec As Double) As Short

    '    'Motion Status
    '    Declare Function B_DMC_01_motion_done Lib "PCI_DMC_01.dll" Alias "_DMC_01_motion_done" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef MC_status As Short) As Short
    '    Declare Function B_DMC_01_motion_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_motion_status" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef MC_status As Integer) As Short
    '    Declare Function B_DMC_01_set_interrutp_buffer Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_interrutp_buffer" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short
    '    'Motion Counter Operating
    '    Declare Function B_DMC_01_get_command Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_command" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef cmd As Integer) As Short
    '    Declare Function B_DMC_01_get_target_pos Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_target_pos" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef pos As Integer) As Short
    '    Declare Function B_DMC_01_get_current_speed Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_current_speed" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef speed As Integer) As Short
    '    Declare Function B_DMC_01_set_position Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_position" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal pos As Integer) As Short
    '    Declare Function B_DMC_01_set_command Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_command" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal cmd As Integer) As Short
    '    Declare Function B_DMC_01_get_position Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_position" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef pos As Integer) As Short
    '    Declare Function B_DMC_01_get_current_speed_rpm Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_current_speed_rpm" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef rpm As Integer) As Short
    '    '////Add new 091103
    '    Declare Function B_DMC_01_get_buffer_length Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_buffer_length" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef bufferLength As Short) As Short



    '    'Torqur Mode
    '    Declare Function B_DMC_01_set_torque_mode Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_torque_mode" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal slope As Integer) As Short
    '    Declare Function B_DMC_01_set_torque Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_torque" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal ratio As Integer) As Short
    '    Declare Function B_DMC_01_set_torque_stop Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_torque_stop" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal tor_stop As Short) As Short
    '    Declare Function B_DMC_01_set_torque_velocity_feed_forward Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_torque_velocity_feed_forward" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal velocity_feed_forward As Integer) As Short
    '    Declare Function B_DMC_01_set_torque_velocity_limit Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_torque_velocity_limit" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal velocity_limit As Integer) As Short
    '    'Velocity Mode
    '    Declare Function B_DMC_01_set_velocity_mode Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_velocity_mode" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Tacc As Double, ByVal Tdec As Double) As Short
    '    Declare Function B_DMC_01_set_velocity Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_velocity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal rpm As Integer) As Short
    '    Declare Function B_DMC_01_set_velocity_stop Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_velocity_stop" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal vel_stop As Short) As Short
    '    Declare Function B_DMC_01_set_velocity_torque_feed_forward Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_velocity_torque_feed_forward" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal torque_feed_forward As Integer) As Short
    '    Declare Function B_DMC_01_set_velocity_torque_limit Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_velocity_torque_limit" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal torque_limit As Integer) As Short
    '    '
    '    Declare Function B_DMC_01_get_torque Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_torque" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef torque As Short) As Short
    '    Declare Function B_DMC_01_get_rpm Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_rpm" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef rpm As Short) As Short

    '    'read servo parameter
    '    Declare Function B_DMC_01_read_servo_parameter Lib "PCI_DMC_01.dll" Alias "_DMC_01_read_servo_parameter" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal group As Short, ByVal idx As Short, ByRef data As Integer) As Short

    '    'write sevvo parameter
    '    Declare Function B_DMC_01_write_servo_parameter Lib "PCI_DMC_01.dll" Alias "_DMC_01_write_servo_parameter" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal group As Short, ByVal idx As Short, ByVal data As Integer) As Short

    '    'Reset Alm
    '    Declare Function B_DMC_01_set_ralm Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_ralm" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short
    '    Declare Function B_DMC_01_get_alm_code Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_alm_code" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef alm_code As Integer) As Short
    '    Declare Function B_DMC_01_master_alm_code Lib "PCI_DMC_01.dll" Alias "_DMC_01_master_alm_code" (ByVal CardNo As Short, ByRef alm_code As Short) As Short
    '    Declare Function B_DMC_01_slave_error Lib "PCI_DMC_01.dll" Alias "_DMC_01_slave_error" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef alm_cnt As Short) As Short

    '    'MISC
    '    Declare Function B_misc_app_get_circle_endpoint Lib "PCI_DMC_01.dll" Alias "_misc_app_get_circle_endpoint" (ByVal start_X As Integer, ByVal start_Y As Integer, ByVal center_x As Integer, ByVal center_y As Integer, ByVal Angle As Double, ByRef end_x As Integer, ByRef end_y As Integer) As Short
    '    Declare Function B_misc_app_get_circle_center_point Lib "PCI_DMC_01.dll" Alias "_misc_app_get_circle_center_point" (ByVal start_X As Integer, ByVal start_Y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal Angle As Double, ByRef center_x As Integer, ByRef center_y As Integer) As Short


    '    Declare Function B_misc_set_record_debuging Lib "PCI_DMC_01.dll" Alias "_misc_set_record_debuging" (ByVal enable As Short) As Short
    '    Declare Function B_misc_open_record_debuging_file Lib "PCI_DMC_01.dll" Alias "_misc_open_record_debuging_file" (ByVal file_name As String, ByVal B_open As Short) As Short

    '    Declare Function B_misc_security Lib "PCI_DMC_01.dll" Alias "_misc_security" (ByVal OtherWord0 As Integer, ByVal OtherWord1 As Integer, ByVal SyntekWord0 As Integer, ByVal SyntekWord1 As Integer, ByRef Password0 As Integer, ByRef Password1 As Integer, ByRef Password2 As Integer, ByRef Password3 As Integer) As Short
    '    Declare Function B_misc_slave_get_serialno Lib "PCI_DMC_01.dll" Alias "_misc_slave_get_serialno" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef SerialNo As Integer) As Short
    '    Declare Function B_misc_slave_check_verifykey Lib "PCI_DMC_01.dll" Alias "_misc_slave_check_verifykey" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef verifykey As Integer, ByRef Lock_state As Short) As Short
    '    Declare Function B_misc_slave_check_userpassword Lib "PCI_DMC_01.dll" Alias "_misc_slave_check_userpassword" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef password_data As Integer, ByRef password_state As Short) As Short
    '    Declare Function B_misc_slave_write_userpassword Lib "PCI_DMC_01.dll" Alias "_misc_slave_write_userpassword" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef password_data As Integer) As Short
    '    Declare Function B_misc_slave_write_verifykey Lib "PCI_DMC_01.dll" Alias "_misc_slave_write_verifykey" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef verifykey As Integer) As Short
    '    Declare Function B_misc_slave_user_data_buffer_write Lib "PCI_DMC_01.dll" Alias "_misc_slave_user_data_buffer_write" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Address As Short, ByRef data As Integer) As Short
    '    Declare Function B_misc_slave_user_data_to_flash Lib "PCI_DMC_01.dll" Alias "_misc_slave_user_data_to_flash" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short
    '    Declare Function B_misc_slave_user_data_buffer_read Lib "PCI_DMC_01.dll" Alias "_misc_slave_user_data_buffer_read" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Address As Short, ByRef data As Integer) As Short

    '    Declare Function B_misc_app_get_spiral_endpoint Lib "PCI_DMC_01.dll" Alias "_misc_app_get_spiral_endpoint" (ByVal start_X As Integer, ByVal start_Y As Integer, ByVal center_x As Integer, ByVal center_y As Integer, ByVal spiral_interval As Integer, ByVal spiral_angle As Integer, ByRef end_x As Integer, ByRef end_y As Integer) As Short



    '    '////////RM IO
    '    Declare Function B_DMC_01_get_rm_input_value Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_rm_input_value" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal port As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_set_rm_input_filter Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_input_filter" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal port As Short, ByVal value As Short) As Short
    '    Declare Function B_DMC_01_set_rm_input_filter_enable Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_input_filter_enable" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal port As Short, ByVal enable As Short) As Short

    '    Declare Function B_DMC_01_set_rm_output_value Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_output_value" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal port As Short, ByVal value As Short) As Short
    '    Declare Function B_DMC_01_get_rm_output_value Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_rm_output_value" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal port As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_set_rm_output_value_error_handle Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_output_value_error_handle" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal port As Short, ByVal value As Short) As Short
    '    Declare Function B_DMC_01_get_rm_output_value_error_handle Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_rm_output_value_error_handle" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal port As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_set_rm_output_active Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_output_active" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal enable As Short) As Short

    '    '///////RM64MN MPG 
    '    Declare Function B_DMC_01_set_rm_mpg_axes_enable Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_mpg_axes_enable" (ByVal CardNo As Short, ByVal MasterNodeID As Short, ByVal MasterSlotID As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal enable As Short, ByVal pulser_ratio As Short, ByRef ratio As Integer, ByRef slop As Integer) As Short
    '    Declare Function B_DMC_01_set_rm_mpg_axes_enable2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_mpg_axes_enable2" (ByVal CardNo As Short, ByVal MasterNodeID As Short, ByVal MasterSlotID As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal enable As Short, ByVal pulser_ratio As Short, ByRef ratio As Integer, ByRef slop As Integer, ByRef denominator As Short) As Short
    '    Declare Function B_DMC_01_set_rm_jog_axes_enable Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_jog_axes_enable" (ByVal CardNo As Short, ByVal MasterNodeID As Short, ByVal MasterSlotID As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal enable As Short, ByVal jog_mode As Short, ByRef jog_speed As Integer, ByRef sec As Double) As Short
    '    '////////
    '    Declare Function B_DMC_01_command_buf_clear Lib "PCI_DMC_01.dll" Alias "_DMC_01_command_buf_clear" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short
    '    Declare Function B_DMC_01_buf_dwell Lib "PCI_DMC_01.dll" Alias "_DMC_01_buf_dwell" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal dwell_cnt As Integer) As Short

    '    'SYNC Move
    '    Declare Function B_DMC_01_sync_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_sync_move" (ByVal CardNo As Short) As Short
    '    Declare Function B_DMC_01_sync_move_config Lib "PCI_DMC_01.dll" Alias "_DMC_01_sync_move_config" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal enable As Short) As Short





    '    '//////SOFT LIMIT
    '    Declare Function B_DMC_01_set_soft_limit Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_soft_limit" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal PLimit As Integer, ByVal NLimit As Integer) As Short
    '    Declare Function B_DMC_01_enable_soft_limit Lib "PCI_DMC_01.dll" Alias "_DMC_01_enable_soft_limit" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Action As Short) As Short
    '    'Action =1 emg stop
    '    'Action =2 sd stop
    '    Declare Function B_DMC_01_disable_soft_limit Lib "PCI_DMC_01.dll" Alias "_DMC_01_disable_soft_limit" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short) As Short
    '    Declare Function B_DMC_01_get_soft_limit_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_soft_limit_status" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef PLimit_sts As Short, ByRef NLimit_sts As Short) As Short



    '    'Get Slave Type
    '    Declare Function B_DMC_01_get_devicetype Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_devicetype" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef DeviceType As Integer, ByRef IdentityObject As Integer) As Short

    '    'Get Slave version
    '    Declare Function B_DMC_01_get_slave_version Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_slave_version" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef version As Short) As Short


    '    'Monitor Parameter
    '    Declare Function B_DMC_01_set_monitor Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_monitor" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal monitorw As Short) As Short
    '    Declare Function B_DMC_01_get_monitor Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_monitor" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef value As Integer) As Short
    '    Declare Function B_DMC_01_get_servo_command Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_servo_command" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef servo_cmd As Integer) As Short
    '    Declare Function B_DMC_01_get_servo_DI Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_servo_DI" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef servo_DI As Short) As Short
    '    Declare Function B_DMC_01_get_servo_DO Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_servo_DO" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef servo_DO As Short) As Short

    '    'DIO Active Buffer
    '    Declare Function B_DMC_01_set_trigger_buf_function Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_trigger_buf_function" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal enable As Short) As Short

    '    Declare Function B_DMC_01_multi_axes_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_multi_axes_move" (ByVal CardNo As Short, ByVal AxisNum As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByRef DistArrary As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    Declare Function B_DMC_01_start_spiral_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_spiral_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal spiral_interval As Integer, ByVal spiral_angle As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_start_spiral2_xy Lib "PCI_DMC_01.dll" Alias "_DMC_01_start_spiral2_xy" (ByVal CardNo As Short, ByRef NodeID As Short, ByRef SlotID As Short, ByVal center_x As Integer, ByVal center_y As Integer, ByVal end_x As Integer, ByVal end_y As Integer, ByVal dir_Renamed As Short, ByVal circlenum As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short


    '    '04_PI Special Function
    '    Declare Function B_DMC_01_set_rm_04pi_ipulser_mode Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_04pi_ipulser_mode" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal mode As Short) As Short
    '    Declare Function B_DMC_01_set_rm_04pi_opulser_mode Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_04pi_opulser_mode" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal mode As Short) As Short
    '    Declare Function B_DMC_01_set_rm_04pi_svon_polarity Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_04pi_svon_polarity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal polarity As Short) As Short
    '    Declare Function B_DMC_01_set_rm_04pi_DO2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_04pi_DO2" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal ON_OFF As Short) As Short
    '    Declare Function B_DMC_01_04pi_set_poweron Lib "PCI_DMC_01.dll" Alias "_DMC_01_04pi_set_poweron" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal ON_OFF As Short) As Short
    '    Declare Function B_DMC_01_set_rm_04pi_homing_ratio Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_04pi_homing_ratio" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal ratio As Short) As Short

    '    Declare Function B_DMC_01_rm_04pi_get_MEL_polarity Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_get_MEL_polarity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef data As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_set_MEL_polarity Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_set_MEL_polarity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal inverse As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_get_PEL_polarity Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_get_PEL_polarity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef data As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_set_PEL_polarity Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_set_PEL_polarity" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal inverse As Short) As Short

    '    'Motion Single Axis

    '    Declare Function B_DMC_01_rm_04pi_md1_start_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_rm_04pi_md1_v_move Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_v_move" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal dir_Renamed As Short, ByVal m_curve As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_start_line2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_line2" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef SlotID As Short, ByRef Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_start_arc Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_arc" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef SlotID As Short, ByRef Center As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_start_line3 Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_line3" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef SlotID As Short, ByRef Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_start_line4 Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_line4" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef SlotID As Short, ByRef Dist As Integer, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_start_arc2 Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_arc2" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef SlotID As Short, ByRef End_Pos As Integer, ByVal Angle As Double, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_rm_04pi_md1_start_arc3 Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_arc3" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef SlotID As Short, ByRef Center As Integer, ByRef End_Pos As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    'UPGRADE_NOTE: dir was upgraded to dir_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
    '    Declare Function B_DMC_01_rm_04pi_md1_start_heli Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_start_heli" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef SlotID As Short, ByRef Center As Integer, ByVal Depth As Integer, ByVal Pitch As Integer, ByVal dir_Renamed As Short, ByVal StrVel As Integer, ByVal MaxVel As Integer, ByVal Tacc As Double, ByVal Tdec As Double, ByVal m_curve As Short, ByVal m_r_a As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_set_gear Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_set_gear" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal numerator As Short, ByVal denominator As Short, ByVal enable As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_p_change Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_p_change" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal NewPos As Integer) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_v_change Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_v_change" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal NewSpeed As Integer, ByVal sec As Double) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_set_soft_limit Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_set_soft_limit" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal PLimit As Integer, ByVal NLimit As Integer, ByVal enable As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_get_soft_limit_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_get_soft_limit_status" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef NLimit_status As Short, ByRef PLimit_status As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_set_sld Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_set_sld" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal enable As Short, ByVal sd_logic As Short, ByVal mode As Short) As Short
    '    Declare Function B_DMC_01_04pi_md1_get_mc_error_code Lib "PCI_DMC_01.dll" Alias "_DMC_01_04pi_md1_get_mc_error_code" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef error_code As Short) As Short
    '    Declare Function B_DMC_01_set_rm_04pi_ref_counter Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_rm_04pi_ref_counter" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal mode As Short) As Short
    '    Declare Function B_DMC_01_rm_04PI_get_buffer Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04PI_get_buffer" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef bufferLength As Short) As Short
    '    Declare Function B_DMC_01_rm_04pi_md1_get_mc_error_code Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04pi_md1_get_mc_error_code" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef error_code As Short) As Short

    '    Declare Function B_DMC_01_link_interrupt Lib "PCI_DMC_01.dll" Alias "_DMC_01_link_interrupt" (ByVal CardNo As Short, ByVal lpCallBackProc As Integer) As Short
    '    Declare Function B_DMC_01_set_int_factor Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_int_factor" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal int_factor As Short) As Short
    '    Declare Function B_DMC_01_int_enable Lib "PCI_DMC_01.dll" Alias "_DMC_01_int_enable" (ByVal CardNo As Short, ByVal NodeID As Short) As Short
    '    Declare Function B_DMC_01_get_int_count Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_int_count" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef count As Short) As Short
    '    Declare Function B_DMC_01_int_disable Lib "PCI_DMC_01.dll" Alias "_DMC_01_int_disable" (ByVal CardNo As Short, ByVal NodeID As Short) As Short
    '    Declare Function B_DMC_01_get_int_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_int_status" (ByVal CardNo As Short, ByVal NodeID As Short, ByRef event_int_status As Short) As Short


    '    Declare Function B_DMC_01_read_security Lib "PCI_DMC_01.dll" Alias "_DMC_01_read_security" (ByVal CardNo As Short, ByVal page As Short, ByRef B_array As Short) As Short
    '    Declare Function B_DMC_01_read_security_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_read_security_status" (ByVal CardNo As Short, ByRef status As Short) As Short
    '    Declare Function B_DMC_01_write_security_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_write_security_status" (ByVal CardNo As Short, ByVal status As Short) As Short
    '    Declare Function B_DMC_01_write_security Lib "PCI_DMC_01.dll" Alias "_DMC_01_write_security" (ByVal CardNo As Short, ByVal page As Short, ByRef B_array As Short) As Short


    '    Declare Function B_DMC_01_check_userpassword Lib "PCI_DMC_01.dll" Alias "_DMC_01_check_userpassword" (ByVal CardNo As Short, ByRef password_data As Integer, ByRef password_state As Short) As Short
    '    Declare Function B_DMC_01_write_userpassword Lib "PCI_DMC_01.dll" Alias "_DMC_01_write_userpassword" (ByVal CardNo As Short, ByRef password_data As Integer) As Short
    '    Declare Function B_DMC_01_check_verifykey Lib "PCI_DMC_01.dll" Alias "_DMC_01_check_verifykey" (ByVal CardNo As Short, ByRef verifykey As Integer, ByRef state As Short) As Short
    '    Declare Function B_DMC_01_write_verifykey Lib "PCI_DMC_01.dll" Alias "_DMC_01_write_verifykey" (ByVal CardNo As Short, ByRef verifykey As Integer) As Short
    '    Declare Function B_DMC_01_read_serialno Lib "PCI_DMC_01.dll" Alias "_DMC_01_read_serialno" (ByVal CardNo As Short, ByRef SerialNo As Integer) As Short


    '    Declare Function B_DMC_01_rm_04da_set_output_value Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_set_output_value" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal value As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_get_return_code Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_get_return_code" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef returncode As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_set_output_range Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_set_output_range" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal range As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_set_output_enable Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_set_output_enable" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal enable As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_set_output_overrange Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_set_output_overrange" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal ON_OFF As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_set_output_error_clear Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_set_output_error_clear" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal ON_OFF As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_read_control_register Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_read_control_register" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef control_register_data As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_get_output_value Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_get_output_value" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_set_output_error_handle Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_set_output_error_handle" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal ON_OFF As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_set_output_offset_value Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_set_output_offset_value" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal value As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_get_output_offset_value Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_get_output_offset_value" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_rm_04da_read_data Lib "PCI_DMC_01.dll" Alias "_DMC_01_rm_04da_read_data" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef data As Short) As Short

    '    Declare Function B_DMC_01_set_04ad_input_range Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_04ad_input_range" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal range As Short) As Short
    '    Declare Function B_DMC_01_get_04ad_input_range Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_04ad_input_range" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef range As Short) As Short
    '    Declare Function B_DMC_01_set_04ad_zero_scale Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_04ad_zero_scale" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short) As Short
    '    Declare Function B_DMC_01_get_04ad_zero_scale_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_04ad_zero_scale_status" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef status As Short) As Short
    '    Declare Function B_DMC_01_set_04ad_full_scale Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_04ad_full_scale" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short) As Short
    '    Declare Function B_DMC_01_get_04ad_full_scale_status Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_04ad_full_scale_status" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef status As Short) As Short
    '    Declare Function B_DMC_01_set_04ad_conversion_time Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_04ad_conversion_time" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal mode As Short) As Short
    '    Declare Function B_DMC_01_get_04ad_conversion_time Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_04ad_conversion_time" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByRef mode As Short) As Short
    '    Declare Function B_DMC_01_get_04ad_data Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_04ad_data" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef value As Short) As Short
    '    Declare Function B_DMC_01_set_04ad_average_mode Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_04ad_average_mode" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal mode As Short) As Short
    '    Declare Function B_DMC_01_get_04ad_average_mode Lib "PCI_DMC_01.dll" Alias "_DMC_01_get_04ad_average_mode" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByRef mode As Short) As Short
    '    Declare Function B_DMC_01_set_04ad_input_enable Lib "PCI_DMC_01.dll" Alias "_DMC_01_set_04ad_input_enable" (ByVal CardNo As Short, ByVal NodeID As Short, ByVal SlotID As Short, ByVal channelno As Short, ByVal ON_OFF As Short) As Short
    '#End Region
End Module
