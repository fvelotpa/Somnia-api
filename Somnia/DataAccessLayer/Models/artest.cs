using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Articoli
/// </summary>
[PrimaryKey("ae_codartf", "ae_forn", "ae_codmarc", "codditt")]
[Table("artest")]
[Index("ae_descr", Name = "artest_i123_2")]
public partial class artest
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo del fornitore
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ae_codartf { get; set; } = null!;

    /// <summary>
    /// Codice Fornitore (business)
    /// </summary>
    [Key]
    public int ae_forn { get; set; }

    /// <summary>
    /// Codice alticolo (solo art. acquisiti in ARTICO)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ae_codart { get; set; }

    /// <summary>
    /// sigla alfanum. fornitore
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ae_siglaforn { get; set; } = null!;

    /// <summary>
    /// Cod. marca/marchio
    /// </summary>
    [Key]
    public short ae_codmarc { get; set; }

    /// <summary>
    /// Status : Blank = valido/attivo D=cancellato E=in esaurimento S=sostituito V=vecchio codice A=altro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ae_status { get; set; } = null!;

    /// <summary>
    /// Descrizione Articolo (1.a parte)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ae_descr { get; set; } = null!;

    /// <summary>
    /// Descrizione Articolo (2.a parte)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ae_desint { get; set; }

    /// <summary>
    /// Un. misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ae_unmis { get; set; } = null!;

    /// <summary>
    /// 2.a Confezione (id dell&apos;imballo secondario)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ae_confez2 { get; set; }

    /// <summary>
    /// Quantita&apos; contenuta in 2.a confezione moltiplicatore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_qtacon2 { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short ae_codiva { get; set; }

    /// <summary>
    /// Codice Gruppo Merceologico
    /// </summary>
    public short ae_gruppo { get; set; }

    /// <summary>
    /// Codice Sottogruppo Merceologico
    /// </summary>
    public short ae_sotgru { get; set; }

    /// <summary>
    /// Classe di sconto
    /// </summary>
    public int ae_clascon { get; set; }

    /// <summary>
    /// Minimo ordinabile (non è detto che sia il lotto !)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_minordin { get; set; }

    /// <summary>
    /// Sottolotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_sublotto { get; set; }

    /// <summary>
    /// rr fence : tempo di fornitura in gg
    /// </summary>
    public short ae_rrfence { get; set; }

    /// <summary>
    /// Codice Artic. sostitutivo (solo per art. con status S)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ae_sostit { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ae_ultagg { get; set; }

    /// <summary>
    /// Codice Famiglia/linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ae_famprod { get; set; } = null!;

    /// <summary>
    /// Codice nomenclatura combinata
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? ae_codnomc { get; set; }

    /// <summary>
    /// Peso lordo (rif.ad un.mis.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_pesolor { get; set; }

    /// <summary>
    /// Peso Netto (rif. ad un.mis.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_pesonet { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ae_note { get; set; }

    /// <summary>
    /// Cod. art. sostituito (solo per art. validi)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ae_sostituito { get; set; }

    /// <summary>
    /// volume (per calcolo vol.) cm3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ae_volume { get; set; }

    /// <summary>
    /// Prezzo Listino pubblico
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ae_prezzopu { get; set; }

    /// <summary>
    /// Data aggiornamento prezzo listino al pubblico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ae_dataggpu { get; set; }

    /// <summary>
    /// Prezzo Listino grossista
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ae_prezzogr { get; set; }

    /// <summary>
    /// Data aggiornamento prezzo listino grossista
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ae_datagggr { get; set; }

    /// <summary>
    /// Codice a barre rif. a ump
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ae_codeump { get; set; }

    /// <summary>
    /// Codice a barre rif. a confez 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ae_codeconf { get; set; }

    /// <summary>
    /// Descrizione 1 Articolo lingua 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ae_descrl1 { get; set; }

    /// <summary>
    /// Descrizione 2 Articolo lingua1
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ae_desintl1 { get; set; }

    /// <summary>
    /// Descrizione 1 Articolo lingua 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ae_descrl2 { get; set; }

    /// <summary>
    /// Descrizione 2 Articolo lingua2
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ae_desintl2 { get; set; }

    /// <summary>
    /// Descrizione 1 Articolo lingua 3
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ae_descrl3 { get; set; }

    /// <summary>
    /// Descrizione 2 Articolo lingua3
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ae_desintl3 { get; set; }
}
