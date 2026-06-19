using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_P_ATE44_5_tipo_prove")]
public partial class ZRD_P_ATE44_5_tipo_prove
{
    public int tipo_prove { get; set; }

    [StringLength(255)]
    public string? nomi_prove { get; set; }

    [StringLength(255)]
    public string? ID_PROVA { get; set; }

    public bool PROVA_ABILITATA { get; set; }

    public string? DESCRIZIONE { get; set; }

    public int? ORDINE_VISUAL { get; set; }

    [StringLength(255)]
    public string? nomi_prove_it_IT { get; set; }

    [StringLength(255)]
    public string? nomi_prove_en_EN { get; set; }

    [StringLength(255)]
    public string? nomi_prove_hu_HU { get; set; }

    [StringLength(255)]
    public string? nomi_prove_de_DE { get; set; }

    [StringLength(255)]
    public string? nomi_prove_es_ES { get; set; }

    [StringLength(255)]
    public string? nomi_prove_fr_FR { get; set; }

    [StringLength(255)]
    public string? nomi_prove_pt_PT { get; set; }
}
