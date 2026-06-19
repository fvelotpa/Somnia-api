using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "eb_tipork", "eb_anno", "eb_serie", "eb_numdoc", "codditt")]
[Table("TTFADIEB")]
public partial class TTFADIEB
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string eb_tipork { get; set; } = null!;

    [Key]
    public short eb_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string eb_serie { get; set; } = null!;

    /// <summary>
    /// num. fatt, differita
    /// </summary>
    [Key]
    public int eb_numdoc { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_1 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_1 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_1 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_1 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_2 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_2 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_2 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_2 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_3 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_3 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_3 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_3 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_4 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_4 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_4 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_4 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_5 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_5 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_5 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_5 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_6 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_6 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_6 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_6 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_7 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_7 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_7 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_7 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_8 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_8 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_8 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_8 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_9 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_9 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_9 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_9 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_10 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_10 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_10 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_10 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_11 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_11 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_11 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_11 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_12 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_12 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_12 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_12 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_13 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_13 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_13 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_13 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_14 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_14 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_14 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_14 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_15 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_15 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_15 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_15 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_16 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_16 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_16 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_16 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_17 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_17 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_17 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_17 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_18 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_18 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_18 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_18 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_19 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_19 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_19 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_19 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_20 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_20 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_20 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_20 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_21 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_21 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_21 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_21 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_22 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_22 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_22 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_22 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_23 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_23 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_23 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_23 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_24 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_24 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_24 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_24 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_25 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_25 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_25 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_25 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_26 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_26 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_26 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_26 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_27 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_27 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_27 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_27 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_28 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_28 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_28 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_28 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_29 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_29 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_29 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_29 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_30 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_30 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_30 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_30 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_31 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_31 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_31 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_31 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_32 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_32 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_32 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_32 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_33 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_33 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_33 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_33 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_34 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_34 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_34 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_34 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_35 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_35 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_35 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_35 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_36 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_36 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_36 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_36 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_37 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_37 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_37 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_37 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_38 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_38 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_38 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_38 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_39 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_39 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_39 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_39 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_40 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_40 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_40 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_40 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_41 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_41 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_41 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_41 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_42 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_42 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_42 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_42 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_43 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_43 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_43 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_43 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_44 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_44 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_44 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_44 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_45 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_45 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_45 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_45 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_46 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_46 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_46 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_46 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_47 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_47 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_47 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_47 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_48 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_48 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_48 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_48 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_49 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_49 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_49 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_49 { get; set; }

    /// <summary>
    /// tipo bolla (B oppure corrispettivo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? eb_tip_50 { get; set; }

    /// <summary>
    /// serie bolla
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? eb_ser_50 { get; set; }

    /// <summary>
    /// num. bolla
    /// </summary>
    public int eb_num_50 { get; set; }

    /// <summary>
    /// data bolla
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? eb_dat_50 { get; set; }

    [Unicode(false)]
    public string? eb_memo { get; set; }
}
