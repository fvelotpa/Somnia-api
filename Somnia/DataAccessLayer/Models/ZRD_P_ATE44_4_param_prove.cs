using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_P_ATE44_4_param_prove")]
public partial class ZRD_P_ATE44_4_param_prove
{
    public int tipo_prove { get; set; }

    public int lista_param_prova { get; set; }

    [StringLength(255)]
    public string caption_param { get; set; } = null!;

    [StringLength(255)]
    public string? unita_misura_param { get; set; }

    [StringLength(255)]
    public string? genere_param { get; set; }

    [Column("default")]
    [StringLength(255)]
    public string? _default { get; set; }

    [StringLength(255)]
    public string? min { get; set; }

    [StringLength(255)]
    public string? max { get; set; }

    [StringLength(255)]
    public string? incremento { get; set; }

    public string? formato { get; set; }

    [StringLength(255)]
    public string? datoCluster { get; set; }

    public int? ORDINE_VISUAL { get; set; }

    [StringLength(255)]
    public string? caption_param_it_IT { get; set; }

    [StringLength(255)]
    public string? caption_param_en_EN { get; set; }

    [StringLength(255)]
    public string? caption_param_hu_HU { get; set; }

    [StringLength(255)]
    public string? caption_param_de_DE { get; set; }

    [StringLength(255)]
    public string? caption_param_es_ES { get; set; }

    [StringLength(255)]
    public string? caption_param_fr_FR { get; set; }

    [StringLength(255)]
    public string? caption_param_pt_PT { get; set; }
}
