using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "dataelab", "ID_CONT")]
[Table("ZRD_M_CROSSANALISI")]
public partial class ZRD_M_CROSSANALISI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [Column(TypeName = "datetime")]
    public DateTime dataelab { get; set; }

    [Key]
    public int ID_CONT { get; set; }

    public int ID_scar { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? km_codart { get; set; }

    public double Esistenza { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ADATA { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ar_descr { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string ar_famprod { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descfam { get; set; }

    public int? ar_gruppo { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desgmer { get; set; }

    public int? ar_sotgru { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? tb_dessgme { get; set; }

    [Column(TypeName = "money")]
    public decimal? CostoU { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string ar_unmis { get; set; } = null!;

    public short ar_codmarc { get; set; }

    public double? v_cldec { get; set; }

    public double? ValoreU { get; set; }

    public double? Valore { get; set; }

    public double? PesoPerc { get; set; }

    public double? Valtot { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataCreazione { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DataInizio { get; set; }

    public double? Esi_Iniz { get; set; }

    public double? Esi_Media { get; set; }

    public double? Val_Esi_Media { get; set; }

    [Column("V_Esi_M %")]
    public double? V_Esi_M__ { get; set; }

    [Column("V_Esi_M_Prog %")]
    public double? V_Esi_M_Prog__ { get; set; }

    [Column("Classe Giacenza")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Classe_Giacenza { get; set; }

    public double? Freq { get; set; }

    public double? giorni { get; set; }

    public double? carico { get; set; }

    public double? FreqCar { get; set; }

    public double? Rot_Acq { get; set; }

    public double? scarico { get; set; }

    public double? Val_scarico { get; set; }

    [Column("V_Sca %")]
    public double? V_Sca__ { get; set; }

    [Column("V_Sca % Pro")]
    public double? V_Sca___Pro { get; set; }

    [Column("Classe Consumo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Classe_Consumo { get; set; }

    public double? FreqSca { get; set; }

    public double? Rot_Vnd { get; set; }

    public int? FreqSetSca { get; set; }

    public int? FreqSetCar { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? DescrizioneElab { get; set; }

    public double? Sigma { get; set; }

    public double? LeedTime { get; set; }

    public int? ggRitFor { get; set; }

    public double? K { get; set; }

    public double? SC { get; set; }

    public double? SP { get; set; }

    public double? SS { get; set; }

    public double? STot { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? CodElab { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Classe_Freq { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataNote { get; set; }

    public int? CodFor { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? DescFor { get; set; }
}
