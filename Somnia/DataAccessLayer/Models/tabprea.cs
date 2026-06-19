using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contrib.previdenziali in acconto
/// </summary>
[PrimaryKey("tb_codprea", "tb_anno")]
[Table("tabprea")]
public partial class tabprea
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codprea { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desprea { get; set; }

    /// <summary>
    /// Considera redditi negativi (0=no / 1=si)
    /// </summary>
    public short tb_aredneg { get; set; }

    /// <summary>
    /// Considera reddito  (0=anno corrente / 1=anno precedente)
    /// </summary>
    public short tb_atipredd { get; set; }

    /// <summary>
    /// Contrib.integr.su (0=vol.affari Iva anno corr./1=redd.anno corr./2=vol.affari Iva anno prec.)
    /// </summary>
    public short tb_aintegr { get; set; }

    /// <summary>
    /// 0=nessun patronato / 1=Inapa / 2=Enasco
    /// </summary>
    public short tb_atpente { get; set; }

    /// <summary>
    /// 1=art.,comm./2=impr.agr./3=coadiuv./4=non mutuati/5=profess.no integ./6=profess.con integ./7=stranieri/8=dipend.,pens./9=non mutuati
    /// </summary>
    public short tb_acontrib { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: reddito minimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_aivs1min { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: reddito massimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_aivs1max { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: aliquota di assoggett.fino al reddito massimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aivs1aln { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: aliquota di assoggett.fino al reddito massimo per coadiuv. &lt; 21 anni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aivs1alc { get; set; }

    /// <summary>
    /// Ivs 2&apos; fascia: reddito massimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_aivs2max { get; set; }

    /// <summary>
    /// Ivs 2&apos; fascia: aliquota di assoggett.fino al reddito massimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? tb_aivs2aln { get; set; }

    /// <summary>
    /// Ivs 2&apos; fascia: aliquota di assoggett.fino al reddito massimo per coadiuv. &lt; 21 anni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aivs2alc { get; set; }

    /// <summary>
    /// Profess.mese di inizio della contribuzione
    /// </summary>
    public short tb_aprofmese { get; set; }

    /// <summary>
    /// Profess. reddito minimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_aprofmin { get; set; }

    /// <summary>
    /// Profess. reddito massimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_aprofmax { get; set; }

    /// <summary>
    /// Profess. aliquota di assoggett.fino al reddito massimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aprofal { get; set; }

    /// <summary>
    /// Profess. % del contributo dovuto da versare come 1&apos; rata di acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aprofalm { get; set; }

    /// <summary>
    /// Profess. % del contributo dovuto da versare come 2&apos; rata di acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aprofaln { get; set; }

    /// <summary>
    /// Amministratori locali: reddito da non tassare perchè già assoggettato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_aammloc { get; set; }

    /// <summary>
    /// Integr.profess. reddito minimo sogg.ad integrazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_aintegmin { get; set; }

    /// <summary>
    /// Integr.profess. aliquota da applicare per integrazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aintegali { get; set; }
}
