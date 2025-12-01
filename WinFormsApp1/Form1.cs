import { useState, useEffect } from "react";
import { Header } from "@/components/Header";
import { ActionButtons } from "@/components/ActionButtons";
import { DataTable } from "@/components/DataTable";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useToast } from "@/hooks/use-toast";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogFooter,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";

interface Person
{
    id: number;
  name: string;
  age: number;
  email: string;
}

const STORAGE_KEY = "people_data";

const Index = () => {
const [data, setData] = useState<Person[]>([]);
const [selectedId, setSelectedId] = useState < number | null > (null);
const [formName, setFormName] = useState("");
const [formAge, setFormAge] = useState("");
const [formEmail, setFormEmail] = useState("");
const [isEditDialogOpen, setIsEditDialogOpen] = useState(false);
const [editingPerson, setEditingPerson] = useState < Person | null > (null);
const { toast } = useToast();

// Load data sa localStorage
useEffect(() => {
    const savedData = localStorage.getItem(STORAGE_KEY);
    if (savedData)
    {
        try
        {
            const parsed = JSON.parse(savedData);
            setData(parsed);
        }
        catch (error)
        {
            console.error("Error loading data:", error);
        }
    }
}, []);

// Save data sa localStorage pag mo changes
useEffect(() => {
    if (data.length > 0)
    {
        localStorage.setItem(STORAGE_KEY, JSON.stringify(data));
    }
}, [data]);

const handleAdd = () => {
if (!formName.trim())
{
    toast({
    title: "Validation Error",
        description: "Please enter a name",
        variant: "destructive",
      });
    return;
}

const age = parseInt(formAge);
if (!formAge || isNaN(age))
{
    toast({
    title: "Validation Error",
        description: "Please enter a valid age",
        variant: "destructive",
      });
    return;
}

if (!formEmail.trim())
{
    toast({
    title: "Validation Error",
        description: "Please enter an email",
        variant: "destructive",
      });
    return;
}

const newPerson: Person = {
id: data.length > 0 ? Math.max(...data.map(d => d.id)) + 1 : 1,
      name: formName,
      age: age,
      email: formEmail,
    }
;

setData([...data, newPerson]);
setFormName("");
setFormAge("");
setFormEmail("");

toast({
title: "Success",
      description: "Person added successfully",
    });
  };

const handleEdit = () => {
    if (selectedId === null)
    {
        toast({
        title: "No Selection",
        description: "Please select a person to edit",
        variant: "destructive",
      });
        return;
    }

    const person = data.find(d => d.id === selectedId);
    if (person)
    {
        setEditingPerson({ ...person });
        setIsEditDialogOpen(true);
    }
};

const handleSaveEdit = () => {
    if (!editingPerson) return;

    if (!editingPerson.name.trim() || !editingPerson.email.trim() || isNaN(editingPerson.age))
    {
        toast({
        title: "Validation Error",
        description: "Please fill all fields correctly",
        variant: "destructive",
      });
        return;
    }

    setData(data.map(p => p.id === editingPerson.id ? editingPerson : p));
    setIsEditDialogOpen(false);
    setEditingPerson(null);

    toast({
    title: "Success",
      description: "Person updated successfully",
    });
};

const handleDelete = () => {
    if (selectedId === null)
    {
        toast({
        title: "No Selection",
        description: "Please select a person to delete",
        variant: "destructive",
      });
        return;
    }

    setData(data.filter(d => d.id !== selectedId));
    setSelectedId(null);

    toast({
    title: "Deleted",
      description: "Person removed successfully",
      variant: "destructive",
    });
};

return (

  < div className = "min-h-screen bg-gradient-to-br from-background to-muted" >

    < Header />


    < main className = "container mx-auto px-4 py-8" >

      < div className = "grid lg:grid-cols-3 gap-6" >
          {/* Form Section */}
          < Card className = "lg:col-span-1 shadow-xl h-fit" >
            < CardHeader >
              < CardTitle className = "text-primary" > Record Details </ CardTitle >
            </ CardHeader >
            < CardContent className = "space-y-4" >
              < div className = "space-y-2" >
                < Label htmlFor = "name" > Name </ Label >
                < Input
                  id = "name"
                  placeholder = "Enter name"
                  value ={ formName}
onChange ={ (e) => setFormName(e.target.value)}
className = "transition-all focus:ring-2 focus:ring-primary"
/>

</ div >


< div className = "space-y-2" >

< Label htmlFor = "age" > Age </ Label >

< Input
                  id = "age"
                  type = "number"
                  placeholder = "Enter age"
                  value ={ formAge}
onChange ={ (e) => setFormAge(e.target.value)}
className = "transition-all focus:ring-2 focus:ring-primary"
/>

</ div >


< div className = "space-y-2" >

< Label htmlFor = "email" > Email </ Label >

< Input
                  id = "email"
                  type = "email"
                  placeholder = "Enter email"
                  value ={ formEmail}
onChange ={ (e) => setFormEmail(e.target.value)}
className = "transition-all focus:ring-2 focus:ring-primary"
/>

</ div >


< ActionButtons
                onAdd ={ handleAdd}
onEdit ={ handleEdit}
onDelete ={ handleDelete}
hasSelection ={ selectedId !== null}
              />
            </ CardContent >
          </ Card >

          {/* Table Section */}
          < div className = "lg:col-span-2 space-y-4" >
            < Card className = "shadow-xl" >
              < CardHeader >
                < CardTitle className = "text-primary" > Records </ CardTitle >
              </ CardHeader >
              < CardContent >
                < DataTable
                  data ={ data}
selectedId ={ selectedId}
onSelect ={ setSelectedId}
                />
              </ CardContent >
            </ Card >
          </ div >
        </ div >
      </ main >

      {/* Edit Dialog */}
      < Dialog open ={ isEditDialogOpen}
onOpenChange ={ setIsEditDialogOpen}>
        < DialogContent >
          < DialogHeader >
            < DialogTitle > Edit Person </ DialogTitle >
          </ DialogHeader >
          < div className = "space-y-4 py-4" >
            < div className = "space-y-2" >
              < Label htmlFor = "edit-name" > Name </ Label >
              < Input
                id = "edit-name"
                value ={ editingPerson?.name || ""}
onChange ={ (e) => setEditingPerson(prev => prev ? { ...prev, name: e.target.value} : null)}
              />
            </ div >
            < div className = "space-y-2" >
              < Label htmlFor = "edit-age" > Age </ Label >
              < Input
                id = "edit-age"
                type = "number"
                value ={ editingPerson?.age || ""}
onChange ={ (e) => setEditingPerson(prev => prev ? { ...prev, age: parseInt(e.target.value)} : null)}
              />
            </ div >
            < div className = "space-y-2" >
              < Label htmlFor = "edit-email" > Email </ Label >
              < Input
                id = "edit-email"
                type = "email"
                value ={ editingPerson?.email || ""}
onChange ={ (e) => setEditingPerson(prev => prev ? { ...prev, email: e.target.value} : null)}
              />
            </ div >
          </ div >
          < DialogFooter >
            < Button variant = "outline" onClick ={ () => setIsEditDialogOpen(false)}>
              Cancel
            </ Button >
            < Button onClick ={ handleSaveEdit}>
              Save Changes
            </ Button >
          </ DialogFooter >
        </ DialogContent >
      </ Dialog >
    </ div >
  );
};

export default Index;
