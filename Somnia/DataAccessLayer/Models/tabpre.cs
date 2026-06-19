using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Contrib.previdenziali a saldo
/// </summary>
[PrimaryKey("tb_codpres", "tb_anno")]
public partial class tabpre
{
    /// <summary>
    /// Codice elemento
    /// </summary>
    [Key]
    public short tb_codpres { get; set; }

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
    public string? tb_despres { get; set; }

    /// <summary>
    /// Considera redditi negativi (0=no / 1=si)
    /// </summary>
    public short tb_sredneg { get; set; }

    /// <summary>
    /// Considera reddito  (0=anno corrente / 1=anno precedente)
    /// </summary>
    public short tb_stipredd { get; set; }

    /// <summary>
    /// Contrib.integr.su (0=vol.affari Iva anno corr./1=redd.anno corr./2=vol.affari Iva anno prec.)
    /// </summary>
    public short tb_sintegr { get; set; }

    /// <summary>
    /// 0=nessun patronato / 1=Inapa / 2=Enasco
    /// </summary>
    public short? tb_stpente { get; set; }

    /// <summary>
    /// 1=art.,comm./2=impr.agr./3=coadiuv./4=non mutuati/5=profess.no integ./6=profess.con integ./7=stranieri/8=dipend.,pens./9=non mutuati
    /// </summary>
    public short tb_scontrib { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: reddito minimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivs1min { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: reddito massimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivs1max { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: aliquota di assoggett.fino al reddito massimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? tb_sivs1aln { get; set; }

    /// <summary>
    /// Ivs 1&apos; fascia: aliquota di assoggett.fino al reddito massimo per coadiuv. &lt; 21 anni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_sivs1alc { get; set; }

    /// <summary>
    /// Ivs 2&apos; fascia: reddito massimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivs2max { get; set; }

    /// <summary>
    /// Ivs 2&apos; fascia: aliquota di assoggett.fino al reddito massimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_sivs2aln { get; set; }

    /// <summary>
    /// Ivs 2&apos; fascia: aliquota di assoggett.fino al reddito massimo per coadiuv. &lt; 21 anni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal? tb_sivs2alc { get; set; }

    /// <summary>
    /// Ivs contributo mensile di maternità (periodo Gennaio - Giugno)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivsmata { get; set; }

    /// <summary>
    /// Ivs contributo mensile di maternità (periodo Luglio - Dicembre)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivsmatb { get; set; }

    /// <summary>
    /// Ivs contributo fisso annuo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivsfissn { get; set; }

    /// <summary>
    /// Ivs contributo fisso annuo per coadiuv. &lt; 21 anni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivsfissc { get; set; }

    /// <summary>
    /// Ivs contributo per quota associativa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sivsqass { get; set; }

    /// <summary>
    /// Profess.mese di inizio della contribuzione
    /// </summary>
    public short tb_sprofmese { get; set; }

    /// <summary>
    /// Profess. reddito minimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_sprofmin { get; set; }

    /// <summary>
    /// Profess. reddito massimo sogg.a contribuz.previdenziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sprofmax { get; set; }

    /// <summary>
    /// Profess. aliquota di assoggett.fino al reddito massimo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_sprofal { get; set; }

    /// <summary>
    /// Profess. % del contributo dovuto da versare come saldo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_sprofals { get; set; }

    /// <summary>
    /// Amministratori locali: reddito da non tassare perchè già assoggettato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_sammloc { get; set; }
}
