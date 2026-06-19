using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_getspedizioni
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public short ts_anno { get; set; }

    public int ts_progr { get; set; }

    public int ts_tipo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ts_priorita { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? ts_operat { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_spetrasp { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_speseimb { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_spese { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_acconto { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_residuo { get; set; }

    public short ts_codpaga { get; set; }

    [Unicode(false)]
    public string? ts_note { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ts_datapart { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ts_datapartorig { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ts_spedass { get; set; } = null!;

    [Column(TypeName = "decimal(24, 6)")]
    public decimal ts_valass { get; set; }

    [Unicode(false)]
    public string? ts_notecons { get; set; }

    [Unicode(false)]
    public string? ts_notefatt { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ts_traspacuradi { get; set; } = null!;

    public short ts_codvett { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ts_idtracking { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ts_pagclie { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ts_pagforn { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ts_merpro { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ts_spedabil { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? ts_datins { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ts_opins { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ts_ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ts_opnome { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? xx_tiporkimp { get; set; }

    public short? xx_annoimp { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? xx_serieimp { get; set; }

    public int? xx_numimp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? xx_tiporkord { get; set; }

    public short? xx_annoord { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? xx_serieord { get; set; }

    public int? xx_numord { get; set; }

    public int? xx_contoimp { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? xxo_contoimp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? xx_scorpoimp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? xx_dropshipimp { get; set; }

    public short? xx_valuta { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? xxo_valuta { get; set; }

    [Column(TypeName = "money")]
    public decimal? xx_totdocimp { get; set; }

    public short? xx_tipobfimp { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? xxo_tipobfimp { get; set; }

    [Column(TypeName = "decimal(38, 6)")]
    public decimal? xx_totmerce { get; set; }

    [Column(TypeName = "decimal(38, 6)")]
    public decimal? xx_totdist { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? xx_maxdatconsimp { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? xx_flevas { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? xx_maxdatconsord { get; set; }

    public int? xx_contoord { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? xxo_contoord { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? xx_rilasciatoord { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? xx_confermatoord { get; set; }

    public short? xx_tipobford { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? xxo_tipobford { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? xx_riferimord { get; set; }

    public short? xx_annparord { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? xx_alfparord { get; set; }

    public int? xx_numparord { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? xx_datparord { get; set; }

    public short? xx_codpagaord { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? xxo_codpagaord { get; set; }

    [Column(TypeName = "money")]
    public decimal? xx_totdocord { get; set; }
}
