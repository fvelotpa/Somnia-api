using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class busvw_lead
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int le_codlead { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string le_descr1 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? le_descr2 { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? le_indir { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? le_cap { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? le_citta { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? le_prov { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? le_codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? le_pariva { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? le_telef { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? le_faxtlx { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? le_contatt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_ultagg { get; set; }

    public short le_zona { get; set; }

    public short le_categ { get; set; }

    public short le_agente { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? le_banc1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? le_banc2 { get; set; }

    public int le_abi { get; set; }

    public int le_cab { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? le_note { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? le_stato { get; set; }

    public short le_agente2 { get; set; }

    [Unicode(false)]
    public string? le_note2 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? le_email { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? le_website { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_usaem { get; set; } = null!;

    public short le_codling { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_status { get; set; } = null!;

    public short le_codcana { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? le_opnome { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? le_webuid { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? le_webpwd { get; set; }

    public int le_conto { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? le_siglaric { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string? le_cell { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? le_titolo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? le_libstr1 { get; set; }

    public short le_libint1 { get; set; }

    public short le_codcptr { get; set; }

    public int le_codpartn { get; set; }

    public int le_opinc { get; set; }

    public short le_codperv { get; set; }

    public int le_coddest { get; set; }

    public short le_clascon { get; set; }

    public short le_listino { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_servdtua { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_servdeleted { get; set; } = null!;

    public int le_clircodlprov { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_clirdeleted { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_clirupdated { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? le_clirdtua { get; set; }

    public int le_idoutlo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_privacy { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_contattato { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string le_nonint { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string? le_latitud { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? le_longitud { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? le_inlavoraz { get; set; }

    [Unicode(false)]
    public string? le_notelead { get; set; }

    public short le_codstco { get; set; }

    public int le_capogruppo { get; set; }

    public short le_codcamp { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla1 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla2 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla3 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla4 { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string le_codcla5 { get; set; } = null!;

    public short le_agente3 { get; set; }

    public short le_agente4 { get; set; }

    public short le_agente5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string le_webvis { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string? le_codleadweb { get; set; }

    public int le_versweb { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? le_emailpec { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? le_dtorins { get; set; }

    public int le_przstpoff { get; set; }

    public int le_przstpprev { get; set; }

    public int le_przstpimp { get; set; }

    public int le_przstpddte { get; set; }

    public int le_tipoprzstpoff { get; set; }

    public int le_tipoprzstpprev { get; set; }

    public int le_tipoprzstpimp { get; set; }

    public int le_tipoprzstpddte { get; set; }

    public int le_codleaddest { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? xx_deslead { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string xx_desleaddest { get; set; } = null!;
}
