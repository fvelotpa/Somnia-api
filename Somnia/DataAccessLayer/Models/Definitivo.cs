using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Definitivo")]
public partial class Definitivo
{
    public double? ID_CONT { get; set; }

    [StringLength(255)]
    public string? km_codart { get; set; }

    public double? Esistenza { get; set; }

    [StringLength(255)]
    public string? ar_descr { get; set; }

    public double? ar_famprod { get; set; }

    [StringLength(255)]
    public string? tb_descfam { get; set; }

    public double? ar_gruppo { get; set; }

    [StringLength(255)]
    public string? tb_desgmer { get; set; }

    public double? ar_sotgru { get; set; }

    [StringLength(255)]
    public string? tb_dessgme { get; set; }

    public double? CostoU { get; set; }

    [StringLength(255)]
    public string? ar_unmis { get; set; }

    public double? ar_codmarc { get; set; }

    public double? v_cldec { get; set; }

    public double? ValoreU { get; set; }

    public double? Valore { get; set; }

    public double? PesoPerc { get; set; }

    public double? Valtot { get; set; }

    [StringLength(255)]
    public string? DataCreazione { get; set; }

    [StringLength(255)]
    public string? DataInizio { get; set; }

    public double? Esi_Iniz { get; set; }

    public double? Esi_Media { get; set; }

    public double? Freq { get; set; }

    [Column("n° mov#")]
    public double? n__mov_ { get; set; }

    public double? giorni { get; set; }

    public double? carico { get; set; }

    public double? FreqCar { get; set; }

    [Column("prod/acq#")]
    public double? prod_acq_ { get; set; }

    public double? Rot_Acq { get; set; }

    public double? scarico { get; set; }

    public double? FreqSca { get; set; }

    [Column("Volte/scaric#")]
    public double? Volte_scaric_ { get; set; }

    [Column("Rot_Vnd/scar")]
    public double? Rot_Vnd_scar { get; set; }

    [StringLength(255)]
    public string? xx { get; set; }

    [StringLength(255)]
    public string? OK { get; set; }
}
