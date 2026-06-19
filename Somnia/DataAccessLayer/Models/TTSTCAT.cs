using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "sta_codart", "codditt")]
[Table("TTSTCAT")]
public partial class TTSTCAT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Progressivo
    /// </summary>
    public int sta_progr { get; set; }

    /// <summary>
    /// Cod. art.
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string sta_codart { get; set; } = null!;

    /// <summary>
    /// Cod. alternativo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sta_codalt { get; set; }

    /// <summary>
    /// Un.Mis (articolo)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sta_unmis { get; set; } = null!;

    /// <summary>
    /// descr. articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sta_descr { get; set; }

    /// <summary>
    /// descr. uso interno articolo
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? sta_desint { get; set; }

    /// <summary>
    /// note articolo
    /// </summary>
    [Unicode(false)]
    public string? sta_note { get; set; }

    /// <summary>
    /// moltiplic. prezzo qta (articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_perqta { get; set; }

    /// <summary>
    /// sconto1 (primo scaglione quantità)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont1 { get; set; }

    /// <summary>
    /// sconto2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont2 { get; set; }

    /// <summary>
    /// sconto3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont3 { get; set; }

    /// <summary>
    /// sconto4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont4 { get; set; }

    /// <summary>
    /// sconto5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont5 { get; set; }

    /// <summary>
    /// sconto6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_scont6 { get; set; }

    /// <summary>
    /// Cod. val. 1
    /// </summary>
    public short sta_codvalu1 { get; set; }

    /// <summary>
    /// Da quantità (listini, sul primo listino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant11 { get; set; }

    /// <summary>
    /// A quantità (listini, sul primo listino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant11 { get; set; }

    /// <summary>
    /// Prezzo 1 1.o scaglione qta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz11 { get; set; }

    /// <summary>
    /// Da quantità (listini, sul primo listino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant12 { get; set; }

    /// <summary>
    /// A quantità (listini, sul primo listino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant12 { get; set; }

    /// <summary>
    /// Prezzo 1 2.o scaglione qta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz12 { get; set; }

    /// <summary>
    /// Da quantità (listini, sul primo listino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_daquant13 { get; set; }

    /// <summary>
    /// A quantità (listini, sul primo listino)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_aquant13 { get; set; }

    /// <summary>
    /// Prezzo 1 3.o scaglione qta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz13 { get; set; }

    /// <summary>
    /// Cod. val. 2
    /// </summary>
    public short sta_codvalu2 { get; set; }

    /// <summary>
    /// Prezzo 2 1.o scaglione qta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz21 { get; set; }

    /// <summary>
    /// Prezzo 2 2.o scaglione qta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz22 { get; set; }

    /// <summary>
    /// Prezzo 2 3.o scaglione qta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal sta_prz23 { get; set; }

    /// <summary>
    /// cod. promozione
    /// </summary>
    public short sta_codprom { get; set; }

    /// <summary>
    /// esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_esist { get; set; }

    /// <summary>
    /// prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_prenot { get; set; }

    /// <summary>
    /// ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_ordin { get; set; }

    /// <summary>
    /// impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_impeg { get; set; }

    /// <summary>
    /// disponibilità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_dispon { get; set; }

    /// <summary>
    /// disponibilità netta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sta_dispnet { get; set; }

    /// <summary>
    /// in esuarimento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sta_inesaur { get; set; } = null!;

    /// <summary>
    /// a listino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sta_stalist { get; set; } = null!;

    /// <summary>
    /// des. promozione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? sta_desprom { get; set; }

    /// <summary>
    /// sigla valuta listino 1
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sta_desvalu1 { get; set; }

    /// <summary>
    /// sigla valuta listino 1
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sta_desvalu2 { get; set; }

    /// <summary>
    /// data scad. listino 1(se div. da 31/12/2099)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sta_datscad1 { get; set; }

    /// <summary>
    /// data scad. listino 2 (se div. da 31/12/2099)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sta_datscad2 { get; set; }

    /// <summary>
    /// Nome file immagine catalogo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sta_gif1 { get; set; }

    /// <summary>
    /// Nome file immagine scheda
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sta_gif2 { get; set; }
}
